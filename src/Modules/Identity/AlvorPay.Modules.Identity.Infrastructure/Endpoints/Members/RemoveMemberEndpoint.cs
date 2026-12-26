using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class RemoveMemberEndpoint(MemberAdministration administration) : Endpoint<RemoveMemberRequest>
{
    public override void Configure()
    {
        Delete("portal/merchants/{merchantId:guid}/members/{userId:guid}");
        Permissions(MerchantPermissions.MembersWrite);
        Summary(summary => summary.Summary = "Remove someone's access to a merchant");
    }

    public override async Task HandleAsync(RemoveMemberRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.RemoveAsync(
            req.MerchantId,
            req.UserId,
            User.GetMerchantRole(),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct)).ToHttpResult());
}
