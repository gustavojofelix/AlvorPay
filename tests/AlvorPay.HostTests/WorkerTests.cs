extern alias worker;

using System.Net;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace AlvorPay.HostTests;

public sealed class WorkerTests
{
    [Fact]
    public async Task The_worker_is_live_but_not_ready_without_its_dependencies()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        using WebApplicationFactory<worker::Program> factory = Create(password: "x");
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage live = await client.GetAsync("/health/live", cancellationToken);
        using HttpResponseMessage ready = await client.GetAsync("/health/ready", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
    }

    [Fact]
    public void The_worker_refuses_to_start_without_a_broker_password()
    {
        using WebApplicationFactory<worker::Program> factory = Create(password: string.Empty);

        OptionsValidationException exception =
            Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("Password", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void The_worker_refuses_to_start_without_a_webhook_encryption_key()
    {
        using WebApplicationFactory<worker::Program> factory = Create(password: "x", encryptionKey: string.Empty);

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("Webhooks:EncryptionKeys", exception.Message, StringComparison.Ordinal);
    }

    /// <summary>A module without a dispatcher saves events that nobody ever receives.</summary>
    [Fact]
    public void Every_module_that_can_save_events_has_a_dispatcher_and_a_clean_up()
    {
        using WebApplicationFactory<worker::Program> factory = Create(password: "x");
        IServiceProvider services = factory.Services;
        List<Type> started = [.. services.GetServices<IHostedService>().Select(service => service.GetType())];

        Type[] contexts =
        [
            typeof(IdentityDbContext), typeof(MerchantsDbContext), typeof(PaymentsDbContext), typeof(WebhooksDbContext),
            typeof(ProvidersDbContext), typeof(ReconciliationDbContext), typeof(BillingDbContext),
        ];
        foreach (Type context in contexts)
        {
            Assert.Contains(typeof(OutboxDispatcher<>).MakeGenericType(context), started);
            Assert.Contains(typeof(MessagingCleanup<>).MakeGenericType(context), started);
        }
    }

    private static WebApplicationFactory<worker::Program> Create(string password, string? encryptionKey = null) =>
        new WebApplicationFactory<worker::Program>().WithWebHostBuilder(builder => builder
            .UseIdentitySettings()
            .UseSetting("ConnectionStrings:AlvorPay", ApiFactory.UnreachableDatabase)
            .UseSetting("RabbitMq:HostName", "127.0.0.1")
            .UseSetting("RabbitMq:Port", "1")
            .UseSetting("RabbitMq:UserName", "x")
            .UseSetting("RabbitMq:Password", password)
            .UseSetting("Webhooks:ActiveEncryptionKey", "test")
            .UseSetting("Webhooks:EncryptionKeys:test", encryptionKey ?? AesSecretProtector.GenerateKey()));
}
