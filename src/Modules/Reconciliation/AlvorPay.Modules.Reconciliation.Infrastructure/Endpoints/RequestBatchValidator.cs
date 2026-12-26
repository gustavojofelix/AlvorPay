using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class RequestBatchValidator : Validator<RequestBatchRequest>
{
    public RequestBatchValidator()
    {
        RuleFor(request => request.Provider).NotEmpty().MaximumLength(50);
        RuleFor(request => request.Day).NotNull().GreaterThanOrEqualTo(new DateOnly(2020, 1, 1));
    }
}
