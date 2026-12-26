using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class PaymentReportValidator : Validator<PaymentReportRequest>
{
    private const int MaxDays = 366;
    private static readonly DateOnly Earliest = new(2020, 1, 1);

    public PaymentReportValidator()
    {
        RuleFor(request => request.From).GreaterThanOrEqualTo(Earliest);
        RuleFor(request => request.To).GreaterThanOrEqualTo(request => request.From)
            .WithMessage("Must not be before the first day.");
        RuleFor(request => request.To)
            .Must((request, to) => to.DayNumber - request.From.DayNumber < MaxDays)
            .WithMessage($"The report can cover up to {MaxDays} days.");
    }
}
