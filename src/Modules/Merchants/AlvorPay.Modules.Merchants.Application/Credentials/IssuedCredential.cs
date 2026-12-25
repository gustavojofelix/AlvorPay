namespace AlvorPay.Modules.Merchants.Application.Credentials;

/// <summary>A new credential. This is the only moment when the full key is available.</summary>
public sealed record IssuedCredential(Guid CredentialId, ApiKey Key);
