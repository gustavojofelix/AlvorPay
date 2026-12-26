using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class InviteStaffValidator : Validator<InviteStaffRequest>
{
    public InviteStaffValidator() => RuleFor(request => request.Role).MustBe<InviteStaffRequest, StaffRole>();
}
