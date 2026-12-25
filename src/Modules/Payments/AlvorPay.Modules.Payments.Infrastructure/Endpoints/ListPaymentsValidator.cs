using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class ListPaymentsValidator : Validator<ListPaymentsRequest>
{
    public ListPaymentsValidator() =>
        RuleFor(request => request.Limit).InclusiveBetween(1, 100).WithMessage("Must be from 1 to 100.");
}
