using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Payments.Application;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Submits and checks payments in the background.</summary>
public sealed class PaymentWorker(PaymentProcessor processor, PaymentOptions options, ILogger<PaymentWorker> logger)
    : PollingWorker(options.MaxConcurrency, options.PollingInterval, logger)
{
    protected override Task<bool> ProcessNextAsync(CancellationToken cancellationToken) =>
        processor.ProcessNextAsync(cancellationToken);
}
