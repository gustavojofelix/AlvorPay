using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application.Access;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ChangeStaffRoleEndpoint(UserAdministration administration) : Endpoint<ChangeStaffRoleRequest>
{
    public override void Configure()
    {
        Put("admin/users/{userId:guid}/staff-role");
        Permissions(PlatformPermissions.UsersWrite);
        Summary(summary => summary.Summary = "Change or remove a staff role");
    }

    public override async Task HandleAsync(ChangeStaffRoleRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ChangeStaffRoleAsync(
            req.UserId,
            EnumText.Parse<StaffRole>(req.Role),
            User.GetUserId(),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct)).ToHttpResult());
}
