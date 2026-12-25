extern alias api;
extern alias worker;

using System.Net.Http.Headers;
using AlvorPay.Admin;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Payments.Infrastructure;
using AlvorPay.Modules.Providers.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting.Internal;
using Npgsql;
using RabbitMQ.Client;

namespace AlvorPay.IntegrationTests.Platform;

/// <summary>The real API, worker and administrative commands on a migrated database of their own.</summary>
public sealed class PlatformHarness : IAsyncDisposable
{
    private readonly Containers _containers;
    private readonly string _name;
    private readonly string _connectionString;
    private readonly List<IDisposable> _factories = [];

    private static readonly Dictionary<string, string?> MockProvider = new()
    {
        ["Providers:EnableMock"] = "true",
        ["Providers:Routes:MPESA"] = "MOCK",
        ["Providers:Routes:EMOLA"] = "MOCK",
    };

    private PlatformHarness(Containers containers)
    {
        _containers = containers;
        _name = $"p{Guid.NewGuid():N}";
        _connectionString = new NpgsqlConnectionStringBuilder(containers.Postgres.GetConnectionString())
        {
            Database = _name,
        }.ConnectionString;

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AlvorPay"] = _connectionString,
                ["ApiCredentials:Environment"] = "Sandbox",
            }.Concat(MockProvider))
            .Build();
        ServiceCollection services = new();
        services.AddLogging();
        services.AddSingleton<TimeProvider>(Time);
        services.AddPostgres(configuration);
        services.AddMerchantsModule(configuration);
        services.AddProvidersModule(configuration, new HostingEnvironment { EnvironmentName = "Test" });
        services.AddPaymentsModule(configuration);
        services.AddAuditModule();
        services.AddSingleton<AdminCommands>();
        Services = services.BuildServiceProvider(validateScopes: true);
    }

    public ServiceProvider Services { get; }

    /// <summary>The clock used by <see cref="Services"/>. The API and worker hosts use the real time.</summary>
    public AdjustableTime Time { get; } = new();

    public static async Task<PlatformHarness> StartAsync(Containers containers)
    {
        PlatformHarness harness = new(containers);
        await harness.RunAsync("migrate");
        return harness;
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
                foreach ((string key, string? value) in MockProvider)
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
            .WithWebHostBuilder(builder => MockProvider
                .Aggregate(builder, (host, setting) => host.UseSetting(setting.Key, setting.Value))
                .UseSetting("ConnectionStrings:AlvorPay", _connectionString)
                .UseSetting("RabbitMq:HostName", broker.HostName)
                .UseSetting("RabbitMq:Port", broker.Port.ToString(System.Globalization.CultureInfo.InvariantCulture))
                .UseSetting("RabbitMq:VirtualHost", _name)
                .UseSetting("RabbitMq:UserName", broker.UserName)
                .UseSetting("RabbitMq:Password", broker.Password));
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
    }
}
