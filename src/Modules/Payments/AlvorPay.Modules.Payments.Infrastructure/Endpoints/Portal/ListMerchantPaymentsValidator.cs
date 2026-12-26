using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListMerchantPaymentsValidator : Validator<ListMerchantPaymentsRequest>
{
    public ListMerchantPaymentsValidator() => Include(new PaymentFilterValidator());
}
