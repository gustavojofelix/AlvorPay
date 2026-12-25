using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure.Processing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Webhooks;

/// <summary>A merchant with a webhook, and a worker that moves only when a test says so.</summary>
public sealed class WebhookTester : IAsyncDisposable
{
    private WebhookTester(PlatformHarness harness, WebhookReceiver receiver, TestMerchant merchant, string[] webhook)
    {
        Harness = harness;
        Receiver = receiver;
        Merchant = merchant;
        EndpointId = webhook[0];
        SecretId = webhook[1];
        Secret = webhook[2];
    }

    public PlatformHarness Harness { get; }

    public WebhookReceiver Receiver { get; }

    public TestMerchant Merchant { get; }

    public string EndpointId { get; }

    public string SecretId { get; }

    public string Secret { get; }

    public WebhookProcessor Processor => Harness.Services.GetRequiredService<WebhookProcessor>();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public static async Task<WebhookTester> StartAsync(Containers containers)
    {
        PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        WebhookReceiver receiver = await WebhookReceiver.StartAsync();
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        return new WebhookTester(harness, receiver, merchant, await RegisterAsync(harness, merchant, receiver.Url));
    }

    /// <returns>The webhook ID, the secret ID and the secret.</returns>
    public static async Task<string[]> RegisterAsync(PlatformHarness harness, TestMerchant merchant, string url) =>
        Values(await harness.RunAsync("register-webhook", merchant.ApplicationId.ToString(), url));

    public static string[] Values(string output) =>
        [.. output.Split('\n', StringSplitOptions.TrimEntries).Take(3).Select(line => line.Split(' ')[^1])];

    /// <summary>Delivers a payment event to the module, as the broker would.</summary>
    public async Task<PaymentFinished> FinishPaymentAsync(TestMerchant? merchant = null, PaymentFinished? repeat = null)
    {
        merchant ??= Merchant;
        PaymentFinished finished = repeat ?? new PaymentFinished
        {
            Id = Guid.CreateVersion7(),
            OccurredAt = DateTimeOffset.UtcNow,
            MerchantId = merchant.Id,
            ApplicationId = merchant.ApplicationId,
            PaymentId = Guid.CreateVersion7(),
            Status = "SUCCEEDED",
        };
        await Harness.Services
            .GetRequiredService<InboxProcessor<WebhooksDbContext, PaymentFinished, QueuePaymentWebhook>>()
            .ProcessAsync("webhooks", finished, Cancellation);
        return finished;
    }

    /// <summary>Sends until nothing is due.</summary>
    public async Task SendAsync()
    {
        while (await Processor.ProcessNextAsync(Cancellation))
        {
        }
    }

    /// <summary>Moves the clock past the next retry and sends.</summary>
    public Task SendLaterAsync()
    {
        Harness.Time.Advance(TimeSpan.FromHours(15));
        return SendAsync();
    }

    public async Task<List<WebhookDelivery>> LoadAsync()
    {
        await using AsyncServiceScope scope = Harness.CreateScope(platform: true);
        return await scope.ServiceProvider.GetRequiredService<WebhooksDbContext>().Deliveries
            .AsNoTracking().Include(delivery => delivery.Attempts.OrderBy(attempt => attempt.StartedAt))
            .OrderBy(delivery => delivery.CreatedAt).ToListAsync(Cancellation);
    }

    public async ValueTask DisposeAsync()
    {
        await Harness.DisposeAsync();
        await Receiver.DisposeAsync();
    }
}
