using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>An API key. The secret itself is never stored, only its hash.</summary>
public sealed class ApiCredential : IMerchantOwned
{
    internal ApiCredential(
        Guid id,
        Guid merchantId,
        Guid applicationId,
        string keyId,
        byte[] secretHash,
        CredentialEnvironment environment,
        IReadOnlyList<string> scopes,
        DateTimeOffset createdAt)
    {
        Id = id;
        MerchantId = merchantId;
        ApplicationId = applicationId;
        KeyId = keyId;
        SecretHash = secretHash;
        Environment = environment;
        Scopes = scopes;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid ApplicationId { get; }

    /// <summary>The public part of the key, used to find it and safe to display.</summary>
    public string KeyId { get; }

    public byte[] SecretHash { get; }

    public CredentialEnvironment Environment { get; }

    /// <summary>What the key may be used for, such as <c>payments:read</c>.</summary>
    public IReadOnlyList<string> Scopes { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    /// <summary>Correct to about a minute, so that a busy key does not cause a write for every request.</summary>
    public DateTimeOffset? LastUsedAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public bool IsActive => RevokedAt is null;

    internal void Revoke(DateTimeOffset now) => RevokedAt = now;
}
