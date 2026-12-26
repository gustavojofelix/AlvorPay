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

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class InviteStaffEndpoint(InvitationHandler handler) : Endpoint<InviteStaffRequest, CreatedUserResponse>
{
    public override void Configure()
    {
        Post("admin/users");
        Permissions(PlatformPermissions.UsersWrite);
        Summary(summary => summary.Summary = "Give someone a staff role and invite them by email");
    }

    public override async Task HandleAsync(InviteStaffRequest req, CancellationToken ct)
    {
        Result<Guid> result = await handler.InviteStaffAsync(
            req.Name ?? string.Empty,
            req.Email ?? string.Empty,
            EnumText.Parse<StaffRole>(req.Role)!.Value,
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedUserResponse(result.Value))
            : result.Error.ToHttpResult());
    }
}
