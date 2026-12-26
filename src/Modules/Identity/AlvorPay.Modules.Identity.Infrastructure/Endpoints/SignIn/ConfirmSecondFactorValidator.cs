using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class ConfirmSecondFactorValidator : Validator<ConfirmSecondFactorRequest>
{
    public ConfirmSecondFactorValidator() => RuleFor(request => request.Code).NotEmpty().MaximumLength(50);
}
