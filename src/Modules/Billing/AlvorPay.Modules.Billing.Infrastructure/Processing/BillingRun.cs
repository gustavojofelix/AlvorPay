using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Billing.Infrastructure.Processing;

/// <summary>Every hour, drafts the invoices of all periods that have begun.</summary>
public sealed class BillingRun(BillingProcessor processor, ILogger<BillingRun> logger)
    : PeriodicTask(TimeSpan.FromHours(1), logger)
{
    public override async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        while (await processor.ProcessNextAsync(cancellationToken))
        {
        }
    }
}
