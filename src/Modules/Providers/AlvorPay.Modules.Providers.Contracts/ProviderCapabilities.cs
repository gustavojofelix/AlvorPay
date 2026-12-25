namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>Optional operations that a provider is verified to support.</summary>
public sealed record ProviderCapabilities(bool StatusQuery);
