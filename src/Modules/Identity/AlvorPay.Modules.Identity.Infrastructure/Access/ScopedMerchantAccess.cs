using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Identity.Infrastructure.Access;

/// <summary>Reads memberships in a scope of its own, because they decide the tenant of the request.</summary>
internal sealed class ScopedMerchantAccess(IServiceScopeFactory scopeFactory) : IMerchantAccess
{
    public async Task<MerchantMembership?> FindAsync(
        Guid userId,
        Guid merchantId,
        CancellationToken cancellationToken) =>
        (await ReadAsync(userId, merchantId, cancellationToken)).SingleOrDefault();

    public Task<IReadOnlyList<MerchantMembership>> ListMerchantsAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        ReadAsync(userId, merchantId: null, cancellationToken);

    private async Task<IReadOnlyList<MerchantMembership>> ReadAsync(
        Guid userId,
        Guid? merchantId,
        CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Membership lookup");
        IdentityDbContext context = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        List<Membership> rows = await context.Memberships.AsNoTracking()
            .Where(membership => membership.UserId == userId && membership.RemovedAt == null
                && (merchantId == null || membership.MerchantId == merchantId))
            .OrderBy(membership => membership.Id)
            .ToListAsync(cancellationToken);
        return
        [
            .. rows.Select(membership => new MerchantMembership(
                membership.MerchantId,
                membership.Role.ToString().ToUpperInvariant(),
                RolePermissions.For(membership.Role))),
        ];
    }
}
