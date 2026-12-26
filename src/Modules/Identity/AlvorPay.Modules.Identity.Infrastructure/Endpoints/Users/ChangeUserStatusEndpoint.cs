using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ChangeUserStatusEndpoint(UserAdministration administration) : Endpoint<ChangeUserStatusRequest>
{
    public override void Configure()
    {
        Put("admin/users/{userId:guid}/status");
        Permissions(PlatformPermissions.UsersWrite);
        Summary(summary => summary.Summary = "Disable or enable a user. Disabling ends every session at once");
    }

    public override async Task HandleAsync(ChangeUserStatusRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.SetActiveAsync(
            req.UserId,
            req.Status == "ACTIVE",
            User.GetUserId(),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct)).ToHttpResult());
}
