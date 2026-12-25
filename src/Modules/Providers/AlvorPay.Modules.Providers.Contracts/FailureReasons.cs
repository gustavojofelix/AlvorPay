namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>Reasons shown to merchants. They are part of the public API, so keep them stable.</summary>
public static class FailureReasons
{
    public const string Declined = "DECLINED";
    public const string InsufficientFunds = "INSUFFICIENT_FUNDS";
    public const string InvalidCustomer = "INVALID_CUSTOMER";
    public const string ProviderRejected = "PROVIDER_REJECTED";
}
