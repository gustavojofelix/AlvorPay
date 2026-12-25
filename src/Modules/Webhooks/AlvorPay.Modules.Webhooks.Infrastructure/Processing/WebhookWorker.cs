using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Webhooks.Application;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Processing;

/// <summary>Sends webhooks in the background.</summary>
public sealed class WebhookWorker(WebhookProcessor processor, WebhookOptions options, ILogger<WebhookWorker> logger)
    : PollingWorker(options.MaxConcurrency, options.PollingInterval, logger)
{
    protected override Task<bool> ProcessNextAsync(CancellationToken cancellationToken) =>
        processor.ProcessNextAsync(cancellationToken);
}
