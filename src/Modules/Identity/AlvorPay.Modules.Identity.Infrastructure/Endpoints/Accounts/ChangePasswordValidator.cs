using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class ChangePasswordValidator : Validator<ChangePasswordRequest>
{
    public ChangePasswordValidator()
    {
        RuleFor(request => request.CurrentPassword).NotEmpty().MaximumLength(PasswordLimits.MaxLength);
        RuleFor(request => request.NewPassword).NotEmpty().MaximumLength(PasswordLimits.MaxLength);
    }
}
