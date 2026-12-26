using AlvorPay.Modules.Payments.Application;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

/// <summary>A payment as Alvor staff see it, with the merchant it belongs to.</summary>
public record MonitoredPayment : PaymentView
{
    public MonitoredPayment(PaymentView payment, Guid merchantId, string merchantName)
        : base(payment)
    {
        MerchantId = merchantId;
        MerchantName = merchantName;
    }

    public Guid MerchantId { get; }

    public string MerchantName { get; }
}
