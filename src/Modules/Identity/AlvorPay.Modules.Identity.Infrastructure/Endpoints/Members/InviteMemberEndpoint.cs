using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class InviteMemberEndpoint(InvitationHandler handler)
    : Endpoint<InviteMemberRequest, CreatedUserResponse>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/members");
        Permissions(MerchantPermissions.MembersWrite);
        Summary(summary => summary.Summary = "Give someone access to a merchant and invite them by email");
    }

    public override async Task HandleAsync(InviteMemberRequest req, CancellationToken ct)
    {
        Result<Guid> result = await handler.InviteMemberAsync(
            req.MerchantId,
            req.Name ?? string.Empty,
            req.Email ?? string.Empty,
            EnumText.Parse<MerchantRole>(req.Role)!.Value,
            User.GetMerchantRole(),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedUserResponse(result.Value))
            : result.Error.ToHttpResult());
    }
}
