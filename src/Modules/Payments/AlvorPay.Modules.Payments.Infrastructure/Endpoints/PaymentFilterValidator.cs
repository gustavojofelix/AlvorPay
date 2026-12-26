using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class PaymentFilterValidator : Validator<PaymentFilter>
{
    public PaymentFilterValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Status).MustBe<PaymentFilter, PaymentStatus>()
            .When(request => request.Status is not null);
        RuleFor(request => request.Method).MustBe<PaymentFilter, PaymentMethod>()
            .When(request => request.Method is not null);
        RuleFor(request => request.To).GreaterThanOrEqualTo(request => request.From)
            .When(request => request.From is not null && request.To is not null)
            .WithMessage("Must not be before the first day.");
    }
}
