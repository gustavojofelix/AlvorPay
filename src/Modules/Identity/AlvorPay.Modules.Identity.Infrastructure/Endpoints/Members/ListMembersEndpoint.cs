using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class ListMembersEndpoint(IdentityDbContext context)
    : EndpointWithoutRequest<IReadOnlyList<MemberResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/members");
        Permissions(MerchantPermissions.MembersRead);
        Summary(summary => summary.Summary = "List the people who can act for a merchant");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var rows = await context.Memberships.AsNoTracking()
            .Where(membership => membership.RemovedAt == null)
            .Join(
                context.Users,
                membership => membership.UserId,
                user => user.Id,
                (membership, user) => new { Membership = membership, User = user })
            .OrderBy(row => row.Membership.Id)
            .ToListAsync(ct);
        await Send.OkAsync(
            [
                .. rows.Select(row => new MemberResponse(
                    row.User.Id,
                    row.User.Name,
                    row.User.Email,
                    row.Membership.Role.ToString().ToUpperInvariant(),
                    UserStatus.Describe(row.User),
                    row.Membership.CreatedAt)),
            ],
            ct);
    }
}
