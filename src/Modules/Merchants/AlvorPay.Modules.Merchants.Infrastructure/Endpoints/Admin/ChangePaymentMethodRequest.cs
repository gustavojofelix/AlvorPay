namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangePaymentMethodRequest
{
    public Guid MerchantId { get; set; }

    /// <summary>MPESA, EMOLA, VISA or MASTERCARD.</summary>
    public string Method { get; set; } = string.Empty;

    public bool IsEnabled { get; set; }
}
