using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Merchants.Infrastructure;

/// <summary>Reads names in a scope of its own, so the request keeps its limits.</summary>
internal sealed class ScopedMerchantDirectory(IServiceScopeFactory scopeFactory) : IMerchantDirectory
{
    public async Task<IReadOnlyDictionary<Guid, MerchantSummary>> FindAsync(
        IReadOnlyCollection<Guid> merchantIds,
        CancellationToken cancellationToken)
    {
        if (merchantIds.Count == 0)
        {
            return new Dictionary<Guid, MerchantSummary>();
        }

        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Merchant names");
        var rows = await scope.ServiceProvider.GetRequiredService<MerchantsDbContext>().Merchants.AsNoTracking()
            .Where(merchant => merchantIds.Contains(merchant.Id))
            .Select(merchant => new { merchant.Id, merchant.Name, merchant.Status })
            .ToListAsync(cancellationToken);
        return rows.ToDictionary(
            row => row.Id, row => new MerchantSummary(row.Id, row.Name, row.Status.ToText()));
    }
}
