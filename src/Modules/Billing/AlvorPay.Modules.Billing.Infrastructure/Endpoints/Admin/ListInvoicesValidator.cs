using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListInvoicesValidator : Validator<ListInvoicesRequest>
{
    public ListInvoicesValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Status).MustBe<ListInvoicesRequest, InvoiceStatus>()
            .When(request => request.Status is not null);
    }
}
