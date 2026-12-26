using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Processing;

/// <summary>Compares requested batches in the background, one at a time.</summary>
public sealed class ReconciliationWorker(ReconciliationProcessor processor, ILogger<ReconciliationWorker> logger)
    : PollingWorker(maxConcurrency: 1, TimeSpan.FromSeconds(5), logger)
{
    protected override Task<bool> ProcessNextAsync(CancellationToken cancellationToken) =>
        processor.ProcessNextAsync(cancellationToken);
}
