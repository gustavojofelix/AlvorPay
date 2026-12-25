using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

internal sealed class WebhookSecretConfiguration : IEntityTypeConfiguration<WebhookSecret>
{
    public void Configure(EntityTypeBuilder<WebhookSecret> builder)
    {
        builder.ToTable("webhook_secrets");
        builder.HasKey(secret => secret.Id).HasName("pk_webhook_secrets");
        builder.Property(secret => secret.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(secret => secret.EndpointId).HasColumnName("endpoint_id");
        builder.Property(secret => secret.MerchantId).HasColumnName("merchant_id");
        builder.Property(secret => secret.EncryptionKeyId).HasColumnName("encryption_key_id").HasMaxLength(50);
        builder.Property(secret => secret.EncryptedValue).HasColumnName("encrypted_value");
        builder.Property(secret => secret.CreatedAt).HasColumnName("created_at");
        builder.Property(secret => secret.RevokedAt).HasColumnName("revoked_at");
        builder.HasIndex(secret => secret.EndpointId).HasDatabaseName("ix_webhook_secrets_endpoint_id");
    }
}
