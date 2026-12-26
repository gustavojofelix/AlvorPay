using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class SignInValidator : Validator<SignInRequest>
{
    public SignInValidator()
    {
        RuleFor(request => request.Email).NotEmpty().MaximumLength(User.MaxEmailLength);
        RuleFor(request => request.Password).NotEmpty().MaximumLength(PasswordLimits.MaxLength);
    }
}
