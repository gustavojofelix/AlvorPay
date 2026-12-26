using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Reconciliation.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Processing;

/// <summary>Queues yesterday for every provider, once. It looks every hour in case the worker was off at night.</summary>
public sealed class DailyReconciliation(IServiceScopeFactory scopeFactory, ILogger<DailyReconciliation> logger)
    : PeriodicTask(TimeSpan.FromHours(1), logger)
{
    public override async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Daily reconciliation");
        await scope.ServiceProvider.GetRequiredService<ReconciliationAdministration>()
            .RequestYesterdayAsync(cancellationToken);
    }
}
