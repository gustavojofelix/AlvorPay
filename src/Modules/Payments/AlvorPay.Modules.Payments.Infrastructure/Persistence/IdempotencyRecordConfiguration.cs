using AlvorPay.Modules.Payments.Application.Creation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public const int MaxKeyLength = 100;

    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.ToTable("idempotency_records");
        builder.HasKey(record => new { record.ApplicationId, record.Operation, record.Key })
            .HasName("pk_idempotency_records");
        builder.Property(record => record.ApplicationId).HasColumnName("application_id");
        builder.Property(record => record.Operation).HasColumnName("operation").HasMaxLength(50);
        builder.Property(record => record.Key).HasColumnName("key").HasMaxLength(MaxKeyLength);
        builder.Property(record => record.MerchantId).HasColumnName("merchant_id");
        builder.Property(record => record.RequestHash).HasColumnName("request_hash");
        builder.Property(record => record.Response).HasColumnName("response").HasColumnType("jsonb");
        builder.Property(record => record.CreatedAt).HasColumnName("created_at");
        builder.Property(record => record.ExpiresAt).HasColumnName("expires_at");
        builder.HasIndex(record => record.ExpiresAt).HasDatabaseName("ix_idempotency_records_expires_at");
    }
}
