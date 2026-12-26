using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ReconciliationReportValidator : Validator<ReconciliationReportRequest>
{
    private const int MaxDays = 92;

    public ReconciliationReportValidator()
    {
        RuleFor(request => request.From).GreaterThanOrEqualTo(new DateOnly(2020, 1, 1));
        RuleFor(request => request.To).GreaterThanOrEqualTo(request => request.From)
            .WithMessage("Must not be before the first day.");
        RuleFor(request => request.To)
            .Must((request, to) => to.DayNumber - request.From.DayNumber < MaxDays)
            .WithMessage($"The report can cover up to {MaxDays} days.");
    }
}
