namespace AlvorPay.Modules.Merchants.Contracts;

/// <summary>The application behind a valid API key.</summary>
/// <param name="Scopes">What the key may be used for, such as <c>payments:read</c>.</param>
public sealed record AuthenticatedApplication(Guid MerchantId, Guid ApplicationId, IReadOnlyList<string> Scopes);
