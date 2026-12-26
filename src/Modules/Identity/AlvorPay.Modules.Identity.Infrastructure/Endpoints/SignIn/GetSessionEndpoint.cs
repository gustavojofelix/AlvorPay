using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class GetSessionEndpoint(IdentityDbContext context, IMerchantAccess access)
    : EndpointWithoutRequest<SessionResponse>
{
    public override void Configure()
    {
        Get("auth/session");
        Summary(summary => summary.Summary = "Show who is signed in");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Guid userId = User.GetUserId();
        User user = await context.Users.AsNoTracking().SingleAsync(row => row.Id == userId, ct);
        IReadOnlyList<MerchantMembership> memberships = await access.ListMerchantsAsync(userId, ct);
        await Send.OkAsync(
            new SessionResponse(
                UserResponse.From(user),
                user.StaffRole?.ToString().ToUpperInvariant(),
                RolePermissions.For(user.StaffRole),
                [.. memberships.Select(row => new SessionMembershipResponse(row.MerchantId, row.Role, row.Permissions))]),
            ct);
    }
}
