using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ChangeUserStatusValidator : Validator<ChangeUserStatusRequest>
{
    public ChangeUserStatusValidator() => RuleFor(request => request.Status)
        .Must(status => status is "ACTIVE" or "DISABLED").WithMessage("Must be ACTIVE or DISABLED.");
}
