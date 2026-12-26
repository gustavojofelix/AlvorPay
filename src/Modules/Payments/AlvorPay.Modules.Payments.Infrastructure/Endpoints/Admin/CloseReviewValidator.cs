using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class CloseReviewValidator : Validator<CloseReviewRequest>
{
    public CloseReviewValidator() =>
        RuleFor(request => request.Resolution).NotEmpty().MaximumLength(PaymentReview.MaxResolutionLength);
}
