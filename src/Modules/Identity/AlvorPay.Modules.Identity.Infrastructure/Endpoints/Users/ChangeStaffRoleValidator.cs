using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ChangeStaffRoleValidator : Validator<ChangeStaffRoleRequest>
{
    public ChangeStaffRoleValidator() => RuleFor(request => request.Role)
        .MustBe<ChangeStaffRoleRequest, StaffRole>().When(request => request.Role is not null);
}
