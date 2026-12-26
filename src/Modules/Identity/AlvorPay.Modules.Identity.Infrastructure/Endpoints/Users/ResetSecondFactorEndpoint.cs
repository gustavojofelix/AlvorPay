using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ResetSecondFactorEndpoint(UserAdministration administration) : Endpoint<ResetSecondFactorRequest>
{
    public override void Configure()
    {
        Delete("admin/users/{userId:guid}/second-factor");
        Permissions(PlatformPermissions.UsersWrite);
        Summary(summary => summary.Summary = "Remove the authenticator app of someone who lost it");
    }

    public override async Task HandleAsync(ResetSecondFactorRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ResetSecondFactorAsync(
            req.UserId,
            User.GetUserId(),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct)).ToHttpResult());
}
