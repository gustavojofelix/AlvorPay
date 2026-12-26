using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class ChangeApplicationStatusValidator : Validator<ChangeApplicationStatusRequest>
{
    public ChangeApplicationStatusValidator() => RuleFor(request => request.Status)
        .Must(status => status is "ACTIVE" or "DISABLED").WithMessage("Must be ACTIVE or DISABLED.");
}
