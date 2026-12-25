using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Webhooks.Domain;

/// <summary>A signing secret, stored encrypted because signing needs its original value.</summary>
public sealed class WebhookSecret : IMerchantOwned
{
    internal WebhookSecret(
        Guid id,
        Guid endpointId,
        Guid merchantId,
        string encryptionKeyId,
        byte[] encryptedValue,
        DateTimeOffset createdAt)
    {
        Id = id;
        EndpointId = endpointId;
        MerchantId = merchantId;
        EncryptionKeyId = encryptionKeyId;
        EncryptedValue = encryptedValue;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public Guid EndpointId { get; }

    public Guid MerchantId { get; }

    /// <summary>Which encryption key protects the value, so that keys can be replaced.</summary>
    public string EncryptionKeyId { get; }

    public byte[] EncryptedValue { get; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? RevokedAt { get; private set; }

    internal void Revoke(DateTimeOffset now) => RevokedAt = now;
}
