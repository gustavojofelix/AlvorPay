namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class DecideVerificationRequest
{
    public Guid MerchantId { get; set; }

    /// <summary>Required. True when the details were checked and are right. False sends them back.</summary>
    public bool? IsAccepted { get; set; }

    /// <summary>Shown to the merchant. Required to send the details back.</summary>
    public string? Note { get; set; }
}
