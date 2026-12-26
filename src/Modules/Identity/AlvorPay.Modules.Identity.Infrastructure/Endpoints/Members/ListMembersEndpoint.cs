using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using FastEndpoints;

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

    public override async Task HandleAsync(CancellationToken ct) =>
        await Send.OkAsync(await context.ListMembersAsync(Route<Guid>("merchantId"), ct), ct);
}
