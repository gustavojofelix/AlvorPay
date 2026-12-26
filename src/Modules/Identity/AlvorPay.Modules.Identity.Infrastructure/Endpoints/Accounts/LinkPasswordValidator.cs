using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class LinkPasswordValidator : Validator<LinkPasswordRequest>
{
    public LinkPasswordValidator()
    {
        RuleFor(request => request.Token).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Password).NotEmpty().MaximumLength(PasswordLimits.MaxLength);
    }
}
