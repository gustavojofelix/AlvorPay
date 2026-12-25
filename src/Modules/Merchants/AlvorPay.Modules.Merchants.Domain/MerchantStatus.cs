namespace AlvorPay.Modules.Merchants.Domain;

public enum MerchantStatus
{
    Active,

    /// <summary>Cannot start new payments. Existing ones stay visible and may complete.</summary>
    Suspended,
}
