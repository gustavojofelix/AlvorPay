using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

internal sealed class WebhookAttemptConfiguration : IEntityTypeConfiguration<WebhookAttempt>
{
    public void Configure(EntityTypeBuilder<WebhookAttempt> builder)
    {
        builder.ToTable("webhook_attempts");
        builder.HasKey(attempt => attempt.Id).HasName("pk_webhook_attempts");
        builder.Property(attempt => attempt.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(attempt => attempt.DeliveryId).HasColumnName("delivery_id");
        builder.Property(attempt => attempt.MerchantId).HasColumnName("merchant_id");
        builder.Property(attempt => attempt.StartedAt).HasColumnName("started_at");
        builder.Property(attempt => attempt.DurationMilliseconds).HasColumnName("duration_ms");
        builder.Property(attempt => attempt.ResponseStatus).HasColumnName("response_status");
        builder.Property(attempt => attempt.ResponseBody).HasColumnName("response_body")
            .HasMaxLength(WebhookAttempt.MaxBodyLength);
        builder.Property(attempt => attempt.Error).HasColumnName("error").HasMaxLength(50);
        builder.HasIndex(attempt => attempt.DeliveryId).HasDatabaseName("ix_webhook_attempts_delivery_id");
    }
}
