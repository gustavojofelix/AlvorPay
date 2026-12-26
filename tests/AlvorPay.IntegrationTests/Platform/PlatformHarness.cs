extern alias api;
extern alias worker;

using System.Net.Http.Headers;
using AlvorPay.Admin;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.IntegrationTests.Webhooks;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure;
using AlvorPay.Modules.Identity.Infrastructure;
using AlvorPay.Modules.Identity.Infrastructure.Email;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Infrastructure;
using AlvorPay.Modules.Providers.Infrastructure;
using AlvorPay.Modules.Reconciliation.Infrastructure;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting.Internal;
using Npgsql;
using RabbitMQ.Client;

namespace AlvorPay.IntegrationTests.Platform;

/// <summary>The real API, worker and administrative commands on a migrated database of their own.</summary>
public sealed class PlatformHarness : IAsyncDisposable
{
    /// <summary>Signs the callbacks of the mock provider.</summary>
    public const string CallbackSecret = "callback-test-secret";

    private readonly Containers _containers;
    private readonly string _name;
    private readonly string _connectionString;
    private readonly List<IDisposable> _factories = [];

    private static readonly Dictionary<string, string?> TestSettings = new()
    {
        ["Providers:EnableMock"] = "true",
        ["Providers:Routes:MPESA"] = "MOCK",
        ["Providers:Routes:EMOLA"] = "MOCK",
        ["Providers:Mock:CallbackSecret"] = CallbackSecret,
        ["Payments:CheckoutUrl"] = "https://checkout.test/c",
        ["Webhooks:ActiveEncryptionKey"] = "test",
        ["Webhooks:EncryptionKeys:test"] = AesSecretProtector.GenerateKey(),
        ["Webhooks:Timeout"] = "00:00:03",
        ["Identity:ActiveEncryptionKey"] = "test",
        ["Identity:EncryptionKeys:test"] = AesSecretProtector.GenerateKey(),
        ["Identity:PortalUrl"] = "https://portal.test",
        ["Identity:AdminPortalUrl"] = "https://admin.test",
        ["Email:Host"] = "mail.invalid",
        ["Email:From"] = "no-reply@alvorpay.test",
        ["RateLimits:StrictRequestsPerAddress"] = "1000",
    };

    private PlatformHarness(Containers containers)
    {
        _containers = containers;
        _name = $"p{Guid.NewGuid():N}";
        NpgsqlConnectionStringBuilder connection = new(containers.Postgres.GetConnectionString()) { Database = _name };
        OwnerConnectionString = connection.ConnectionString;
        Owner = NpgsqlDataSource.Create(OwnerConnectionString);
        connection.Username = "alvorpay_app";
        connection.Password = "application-test-password";
        _connectionString = connection.ConnectionString;

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AlvorPay"] = _connectionString,
                ["ConnectionStrings:AlvorPayOwner"] = OwnerConnectionString,
                ["ApiCredentials:Environment"] = "Sandbox",
            }.Concat(TestSettings))
            .Build();
        ServiceCollection services = new();
        services.AddLogging();
        services.AddSingleton<TimeProvider>(Time);
        services.AddPostgres(configuration);
        services.AddIdentityModule(configuration);
        services.AddIdentityEmails(configuration, new HostingEnvironment { EnvironmentName = "Test" });
        services.AddSingleton<IEmailSender>(Mailbox);
        services.AddMerchantsModule(configuration);
        services.AddProvidersModule(configuration, new HostingEnvironment { EnvironmentName = "Test" });
        services.AddPaymentsModule(configuration);
        services.AddWebhooksModule(configuration);
        services.AddWebhookSending(configuration);
        services.AddSingleton(WebhookReceiver.CreateSender);
        services.AddScoped<QueuePaymentWebhook>();
        services.AddSingleton<InboxProcessor<WebhooksDbContext, PaymentFinished, QueuePaymentWebhook>>();
        services.AddSingleton<InboxProcessor<WebhooksDbContext, PaymentProgressed, QueuePaymentWebhook>>();
        services.AddSingleton<InboxProcessor<WebhooksDbContext, RefundStatusChanged, QueuePaymentWebhook>>();
        services.AddReconciliationModule();
        services.AddBillingModule();
        services.AddAuditModule();
        services.AddSingleton(configuration);
        services.AddSingleton<DatabaseMigrator>();
        services.AddSingleton<AdminCommands>();
        Services = services.BuildServiceProvider(validateScopes: true);
    }

    public ServiceProvider Services { get; }

    /// <summary>The account that owns the tables. The API, worker and commands use the application account.</summary>
    public NpgsqlDataSource Owner { get; }

    public string OwnerConnectionString { get; }

    /// <summary>The clock used by <see cref="Services"/>. The API and worker hosts use the real time.</summary>
    public AdjustableTime Time { get; } = new();

    /// <summary>The emails that <see cref="Services"/> sent.</summary>
    public Mailbox Mailbox { get; } = new();

    public static async Task<PlatformHarness> StartAsync(Containers containers)
    {
        PlatformHarness harness = new(containers);
        await using NpgsqlConnection connection = new(containers.Postgres.GetConnectionString());
        await connection.OpenAsync();

        // Copying a migrated database takes a fraction of the time that applying every migration does.
        await using NpgsqlCommand copy = connection.CreateCommand();
        copy.CommandText =
            $"CREATE DATABASE {harness._name} TEMPLATE {await containers.GetMigratedDatabaseAsync(MigrateAsync)}";
        await copy.ExecuteNonQueryAsync();
        return harness;
    }

    private static async Task<string> MigrateAsync(Containers containers)
    {
        await using PlatformHarness harness = new(containers);
        await harness.RunAsync("migrate");
        NpgsqlConnection.ClearAllPools();
        return harness._name;
    }

    /// <summary>Runs an administrative command and returns its output.</summary>
    public async Task<string> RunAsync(params string[] args)
    {
        (int exitCode, string output, string error) = await TryRunAsync(args);
        Assert.True(exitCode == 0, error);
        return output;
    }

    public async Task<(int ExitCode, string Output, string Error)> TryRunAsync(params string[] args)
    {
        await using StringWriter output = new();
        await using StringWriter error = new();
        int exitCode = await Services.GetRequiredService<AdminCommands>()
            .RunAsync(args, output, error, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString().Trim(), error.ToString().Trim());
    }

    /// <summary>Registers a merchant with one application and one API key.</summary>
    public async Task<TestMerchant> CreateMerchantAsync(string name)
    {
        string merchantId = await RunAsync("register-merchant", name);
        string applicationId = await RunAsync("register-application", merchantId, $"{name} app");
        TestCredential credential = await IssueAsync(applicationId);
        return new TestMerchant(Guid.Parse(merchantId), Guid.Parse(applicationId), credential);
    }

    /// <summary>Allows a merchant to use the methods that the mock provider supports.</summary>
    public async Task EnablePaymentMethodsAsync(TestMerchant merchant)
    {
        await RunAsync("enable-payment-method", merchant.Id.ToString(), "MPESA");
        await RunAsync("enable-payment-method", merchant.Id.ToString(), "EMOLA");
    }

    public async Task<TestCredential> IssueAsync(string applicationId)
    {
        string[] lines = (await RunAsync("issue-credential", applicationId)).Split('\n', StringSplitOptions.TrimEntries);
        return new TestCredential(lines[0].Split(' ')[^1], lines[1].Split(' ')[^1]);
    }

    public WebApplicationFactory<api::Program> StartApi(params (string Key, string Value)[] settings)
    {
        WebApplicationFactory<api::Program> factory = new WebApplicationFactory<api::Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:AlvorPay", _connectionString);
                builder.UseSetting("ApiCredentials:Environment", "Sandbox");
                foreach ((string key, string? value) in TestSettings)
                {
                    builder.UseSetting(key, value);
                }

                foreach ((string key, string value) in settings)
                {
                    builder.UseSetting(key, value);
                }
            });
        _factories.Add(factory);
        return factory;
    }

    public static HttpClient CreateClient(WebApplicationFactory<api::Program> factory, string? apiKey)
    {
        HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            apiKey is null ? null : new AuthenticationHeaderValue("Bearer", apiKey);
        return client;
    }

    public async Task StartWorkerAsync()
    {
        ConnectionFactory broker = new() { Uri = new Uri(_containers.RabbitMq.GetConnectionString()) };
        await MessagingHarness.RunAsync(_containers.RabbitMq, "rabbitmqctl", "add_vhost", _name);
        await MessagingHarness.RunAsync(
            _containers.RabbitMq, "rabbitmqctl", "set_permissions", "-p", _name, broker.UserName, ".*", ".*", ".*");
        WebApplicationFactory<worker::Program> factory = new WebApplicationFactory<worker::Program>()
            .WithWebHostBuilder(builder => TestSettings
                .Aggregate(builder, (host, setting) => host.UseSetting(setting.Key, setting.Value))
                .UseSetting("ConnectionStrings:AlvorPay", _connectionString)
                .UseSetting("RabbitMq:HostName", broker.HostName)
                .UseSetting("RabbitMq:Port", broker.Port.ToString(System.Globalization.CultureInfo.InvariantCulture))
                .UseSetting("RabbitMq:VirtualHost", _name)
                .UseSetting("RabbitMq:UserName", broker.UserName)
                .UseSetting("RabbitMq:Password", broker.Password)
                .ConfigureTestServices(services => services.AddSingleton(WebhookReceiver.CreateSender)));
        _factories.Add(factory);
        factory.CreateClient().Dispose();
    }

    /// <summary>Opens a scope limited to one merchant, to all of them, or to none.</summary>
    public AsyncServiceScope CreateScope(Guid? merchantId = null, bool platform = false)
    {
        AsyncServiceScope scope = Services.CreateAsyncScope();
        TenantContext tenant = scope.ServiceProvider.GetRequiredService<TenantContext>();
        if (platform)
        {
            tenant.UsePlatform("Test");
        }
        else if (merchantId is { } id)
        {
            tenant.UseMerchant(id);
        }

        return scope;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (IDisposable factory in _factories)
        {
            factory.Dispose();
        }

        await Services.DisposeAsync();
        await Owner.DisposeAsync();
    }
}
