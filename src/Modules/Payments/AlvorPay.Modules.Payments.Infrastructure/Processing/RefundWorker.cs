using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Payments.Application;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Submits and checks refunds in the background.</summary>
public sealed class RefundWorker(RefundProcessor processor, PaymentOptions options, ILogger<RefundWorker> logger)
    : PollingWorker(maxConcurrency: 1, options.PollingInterval, logger)
{
    protected override Task<bool> ProcessNextAsync(CancellationToken cancellationToken) =>
        processor.ProcessNextAsync(cancellationToken);
}
