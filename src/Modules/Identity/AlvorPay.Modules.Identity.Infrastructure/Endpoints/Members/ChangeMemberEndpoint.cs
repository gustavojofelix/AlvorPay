using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class ChangeMemberEndpoint(MemberAdministration administration) : Endpoint<ChangeMemberRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}/members/{userId:guid}");
        Permissions(MerchantPermissions.MembersWrite);
        Summary(summary => summary.Summary = "Change the role of a member");
    }

    public override async Task HandleAsync(ChangeMemberRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ChangeRoleAsync(
            req.MerchantId,
            req.UserId,
            EnumText.Parse<MerchantRole>(req.Role)!.Value,
            User.GetMerchantRole(),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct)).ToHttpResult());
}
