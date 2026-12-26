using AlvorPay.BuildingBlocks.Infrastructure.Http;
using FastEndpoints;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Portal;

public sealed class ListOwnInvoicesValidator : Validator<ListOwnInvoicesRequest>
{
    public ListOwnInvoicesValidator() => this.ValidatePage();
}
