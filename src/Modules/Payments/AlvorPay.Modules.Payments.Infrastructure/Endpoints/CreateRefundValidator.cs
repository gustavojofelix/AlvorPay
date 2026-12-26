using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CreateRefundValidator : Validator<CreateRefundRequest>
{
    public CreateRefundValidator()
    {
        RuleFor(request => request.IdempotencyKey).MustBeIdempotencyKey();
        RuleFor(request => request.Amount).GreaterThan(0).WithMessage("Must be greater than zero.");
        RuleFor(request => request.Reason).NotEmpty().MustBeText(Refund.MaxReasonLength);
    }
}
