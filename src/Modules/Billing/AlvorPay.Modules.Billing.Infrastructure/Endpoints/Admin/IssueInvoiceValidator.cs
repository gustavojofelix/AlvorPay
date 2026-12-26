using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class IssueInvoiceValidator : Validator<IssueInvoiceRequest>
{
    public IssueInvoiceValidator() => RuleFor(request => request.DueOn).NotNull();
}
