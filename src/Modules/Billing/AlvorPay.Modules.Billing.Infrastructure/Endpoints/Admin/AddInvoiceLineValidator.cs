using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class AddInvoiceLineValidator : Validator<AddInvoiceLineRequest>
{
    public AddInvoiceLineValidator()
    {
        RuleFor(request => request.Description).NotEmpty().MaximumLength(InvoiceLine.MaxDescriptionLength);
        RuleFor(request => request.Quantity).InclusiveBetween(1, Invoice.MaxQuantity);
        RuleFor(request => request.UnitPriceMinorUnits).NotNull().InclusiveBetween(0, Plan.MaxAmount);
        RuleFor(request => request.TaxMinorUnits).NotNull().InclusiveBetween(0, Plan.MaxAmount);
    }
}
