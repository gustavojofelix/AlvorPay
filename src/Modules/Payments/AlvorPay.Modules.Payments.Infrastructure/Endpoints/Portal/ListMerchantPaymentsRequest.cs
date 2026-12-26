namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListMerchantPaymentsRequest : PaymentFilter
{
    public Guid? ApplicationId { get; set; }
}
