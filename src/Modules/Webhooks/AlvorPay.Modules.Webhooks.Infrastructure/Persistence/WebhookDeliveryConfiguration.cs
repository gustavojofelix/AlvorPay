using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

internal sealed class WebhookDeliveryConfiguration : IEntityTypeConfiguration<WebhookDelivery>
{
    public void Configure(EntityTypeBuilder<WebhookDelivery> builder)
    {
        builder.ToTable("webhook_deliveries", table => table.HasCheckConstraint(
            "ck_webhook_deliveries_status", EnumText.Check<DeliveryStatus>("status")));
        builder.HasKey(delivery => delivery.Id).HasName("pk_webhook_deliveries");
        builder.Property(delivery => delivery.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(delivery => delivery.MerchantId).HasColumnName("merchant_id");
        builder.Property(delivery => delivery.EndpointId).HasColumnName("endpoint_id");
        builder.Property(delivery => delivery.EventId).HasColumnName("event_id");
        builder.Property(delivery => delivery.EventType).HasColumnName("event_type").HasMaxLength(100);
        builder.Property(delivery => delivery.PaymentId).HasColumnName("payment_id");
        builder.Property(delivery => delivery.RefundId).HasColumnName("refund_id");

        // Text, not jsonb, because the signature covers these exact characters.
        builder.Property(delivery => delivery.Payload).HasColumnName("payload").HasColumnType("text");
        builder.Property(delivery => delivery.Status).HasColumnName("status").HasEnumText();
        builder.Property(delivery => delivery.AttemptCount).HasColumnName("attempt_count");
        builder.Property(delivery => delivery.CreatedAt).HasColumnName("created_at");
        builder.Property(delivery => delivery.NextAttemptAt).HasColumnName("next_attempt_at");
        builder.Property(delivery => delivery.LeasedUntil).HasColumnName("leased_until");
        builder.Property(delivery => delivery.FinishedAt).HasColumnName("finished_at");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<WebhookEndpoint>().WithMany().HasForeignKey(delivery => delivery.EndpointId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_webhook_deliveries_webhook_endpoints");
        builder.HasMany(delivery => delivery.Attempts).WithOne().HasForeignKey(attempt => attempt.DeliveryId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_webhook_attempts_webhook_deliveries");
        builder.HasIndex(delivery => new { delivery.EndpointId, delivery.EventId }).IsUnique()
            .HasDatabaseName("ux_webhook_deliveries_endpoint_id_event_id");
        builder.HasIndex(delivery => new { delivery.MerchantId, delivery.Id })
            .HasDatabaseName("ix_webhook_deliveries_merchant_id_id");
        builder.HasIndex(delivery => delivery.PaymentId).HasDatabaseName("ix_webhook_deliveries_payment_id");
        builder.HasIndex(delivery => delivery.NextAttemptAt)
            .HasDatabaseName("ix_webhook_deliveries_next_attempt_at").HasFilter("next_attempt_at IS NOT NULL");
        builder.HasIndex(delivery => new { delivery.EndpointId, delivery.LeasedUntil })
            .HasDatabaseName("ix_webhook_deliveries_leased").HasFilter("leased_until IS NOT NULL");
        builder.HasIndex(delivery => delivery.FinishedAt)
            .HasDatabaseName("ix_webhook_deliveries_dead").HasFilter("status = 'DEAD'");
    }
}
