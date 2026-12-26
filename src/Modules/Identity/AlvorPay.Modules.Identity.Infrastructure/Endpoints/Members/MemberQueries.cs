using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

internal static class MemberQueries
{
    /// <summary>The people who can act for a merchant. It names the merchant, because staff see every one.</summary>
    public static async Task<IReadOnlyList<MemberResponse>> ListMembersAsync(
        this IdentityDbContext context,
        Guid merchantId,
        CancellationToken cancellationToken)
    {
        var rows = await context.Memberships.AsNoTracking()
            .Where(membership => membership.MerchantId == merchantId && membership.RemovedAt == null)
            .Join(
                context.Users,
                membership => membership.UserId,
                user => user.Id,
                (membership, user) => new { Membership = membership, User = user })
            .OrderBy(row => row.Membership.Id)
            .ToListAsync(cancellationToken);
        return
        [
            .. rows.Select(row => new MemberResponse(
                row.User.Id,
                row.User.Name,
                row.User.Email,
                row.Membership.Role.ToString().ToUpperInvariant(),
                UserStatus.Describe(row.User),
                row.Membership.CreatedAt)),
        ];
    }
}
