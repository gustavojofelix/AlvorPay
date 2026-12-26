using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ListRolesEndpoint : EndpointWithoutRequest<IReadOnlyList<RoleResponse>>
{
    public override void Configure()
    {
        Get("admin/roles");
        Permissions(PlatformPermissions.UsersRead);
        Summary(summary => summary.Summary = "List every role with its permissions");
    }

    public override Task HandleAsync(CancellationToken ct) => Send.OkAsync(
        [
            .. Enum.GetValues<StaffRole>().Select(role =>
                new RoleResponse("STAFF", role.ToString().ToUpperInvariant(), RolePermissions.For(role))),
            .. Enum.GetValues<MerchantRole>().Select(role =>
                new RoleResponse("MERCHANT", role.ToString().ToUpperInvariant(), RolePermissions.For(role))),
        ],
        ct);
}
