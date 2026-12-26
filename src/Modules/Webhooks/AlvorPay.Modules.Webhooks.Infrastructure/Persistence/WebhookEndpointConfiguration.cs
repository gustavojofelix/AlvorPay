using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

internal sealed class WebhookEndpointConfiguration : IEntityTypeConfiguration<WebhookEndpoint>
{
    public const string ActiveIndex = "ux_webhook_endpoints_active_application_id";

    public void Configure(EntityTypeBuilder<WebhookEndpoint> builder)
    {
        builder.ToTable("webhook_endpoints");
        builder.HasKey(endpoint => endpoint.Id).HasName("pk_webhook_endpoints");
        builder.Property(endpoint => endpoint.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(endpoint => endpoint.MerchantId).HasColumnName("merchant_id");
        builder.Property(endpoint => endpoint.ApplicationId).HasColumnName("application_id");
        builder.Property(endpoint => endpoint.Url).HasColumnName("url").HasMaxLength(WebhookEndpoint.MaxUrlLength);
        builder.PrimitiveCollection(endpoint => endpoint.Events).HasColumnName("events").HasColumnType("text[]");
        builder.Property(endpoint => endpoint.CreatedAt).HasColumnName("created_at");
        builder.Property(endpoint => endpoint.UpdatedAt).HasColumnName("updated_at");
        builder.Property(endpoint => endpoint.PausedAt).HasColumnName("paused_at");
        builder.Property(endpoint => endpoint.RemovedAt).HasColumnName("removed_at");
        builder.Ignore(endpoint => endpoint.ActiveSecrets);
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasMany(endpoint => endpoint.Secrets).WithOne().HasForeignKey(secret => secret.EndpointId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_webhook_secrets_webhook_endpoints");
        builder.HasIndex(endpoint => endpoint.MerchantId).HasDatabaseName("ix_webhook_endpoints_merchant_id");
        builder.HasIndex(endpoint => endpoint.ApplicationId).IsUnique()
            .HasDatabaseName(ActiveIndex).HasFilter("removed_at IS NULL");
    }
}
