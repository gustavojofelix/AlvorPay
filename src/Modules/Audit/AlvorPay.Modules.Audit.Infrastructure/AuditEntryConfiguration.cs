using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Audit.Infrastructure;

internal sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("audit_entries");
        builder.HasKey(entry => entry.Id).HasName("pk_audit_entries");
        builder.Property(entry => entry.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(entry => entry.OccurredAt).HasColumnName("occurred_at");
        builder.Property(entry => entry.RecordedAt).HasColumnName("recorded_at");
        builder.Property(entry => entry.MerchantId).HasColumnName("merchant_id");
        builder.Property(entry => entry.Actor).HasColumnName("actor").HasMaxLength(200);
        builder.Property(entry => entry.Origin).HasColumnName("origin").HasMaxLength(200);
        builder.Property(entry => entry.Action).HasColumnName("action").HasMaxLength(100);
        builder.Property(entry => entry.ResourceType).HasColumnName("resource_type").HasMaxLength(100);
        builder.Property(entry => entry.ResourceId).HasColumnName("resource_id");
        builder.Property(entry => entry.IpAddress).HasColumnName("ip_address").HasMaxLength(45);
        builder.Property(entry => entry.CorrelationId).HasColumnName("correlation_id").HasMaxLength(32);
        builder.Property(entry => entry.Details).HasColumnName("details").HasColumnType("jsonb");
        builder.HasIndex(entry => new { entry.MerchantId, entry.OccurredAt })
            .HasDatabaseName("ix_audit_entries_merchant_id_occurred_at");
    }
}
