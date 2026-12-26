namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class ListAllPaymentsRequest : PaymentFilter
{
    public Guid? MerchantId { get; set; }
}
