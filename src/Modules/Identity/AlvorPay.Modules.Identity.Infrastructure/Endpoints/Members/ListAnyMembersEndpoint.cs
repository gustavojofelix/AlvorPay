using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

/// <summary>Staff can see who acts for a merchant. Only the merchant changes it.</summary>
public sealed class ListAnyMembersEndpoint(IdentityDbContext context)
    : EndpointWithoutRequest<IReadOnlyList<MemberResponse>>
{
    public override void Configure()
    {
        Get("admin/merchants/{merchantId:guid}/members");
        Permissions(PlatformPermissions.MerchantsRead);
        Summary(summary => summary.Summary = "List the people who can act for any merchant");
    }

    public override async Task HandleAsync(CancellationToken ct) =>
        await Send.OkAsync(await context.ListMembersAsync(Route<Guid>("merchantId"), ct), ct);
}
