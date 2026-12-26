using AlvorPay.BuildingBlocks.Infrastructure.Http;
using FastEndpoints;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListSubscriptionsValidator : Validator<ListSubscriptionsRequest>
{
    public ListSubscriptionsValidator() => this.ValidatePage();
}
