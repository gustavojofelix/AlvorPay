namespace AlvorPay.Modules.Merchants.Contracts;

/// <summary>The application behind a valid API key.</summary>
/// <param name="CanStartPayments">False when the merchant is suspended. Reading stays allowed.</param>
public sealed record AuthenticatedApplication(Guid MerchantId, Guid ApplicationId, bool CanStartPayments);
