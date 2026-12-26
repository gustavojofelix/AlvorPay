using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Billing.Application;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Billing.Infrastructure.Processing;

/// <summary>Drafts the invoice of one due subscription in its own unit of work.</summary>
public sealed class BillingProcessor(IServiceScopeFactory scopeFactory)
{
    /// <returns>False when nothing was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Billing run");
        return await scope.ServiceProvider.GetRequiredService<BillingRunHandler>().BillNextAsync(cancellationToken);
    }
}
