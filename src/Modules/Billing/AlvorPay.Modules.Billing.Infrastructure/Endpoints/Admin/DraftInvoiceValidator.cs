using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class DraftInvoiceValidator : Validator<DraftInvoiceRequest>
{
    public DraftInvoiceValidator()
    {
        RuleFor(request => request.MerchantId).NotEmpty();
        RuleFor(request => request.PeriodStart).NotNull();
        RuleFor(request => request.PeriodEnd).NotNull();
    }
}
