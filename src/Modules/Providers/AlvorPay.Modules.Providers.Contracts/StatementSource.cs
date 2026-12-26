namespace AlvorPay.Modules.Providers.Contracts;

/// <param name="ProviderCode">The provider that issues the statements.</param>
/// <param name="IsSimulated">The statements describe money that never existed.</param>
public sealed record StatementSource(string ProviderCode, bool IsSimulated);
