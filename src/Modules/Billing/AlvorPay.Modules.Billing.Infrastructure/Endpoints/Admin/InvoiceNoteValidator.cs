using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class InvoiceNoteValidator : Validator<InvoiceNoteRequest>
{
    public InvoiceNoteValidator() =>
        RuleFor(request => request.Note).NotEmpty().MaximumLength(InvoiceEvent.MaxNoteLength);
}
