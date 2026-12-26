using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class DecideVerificationValidator : Validator<DecideVerificationRequest>
{
    public DecideVerificationValidator() => RuleFor(request => request.IsAccepted).NotNull();
}
