using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;

internal sealed class ReconciliationBatchConfiguration : IEntityTypeConfiguration<ReconciliationBatch>
{
    public const string PendingIndex = "ux_reconciliation_batches_pending";

    public void Configure(EntityTypeBuilder<ReconciliationBatch> builder)
    {
        builder.ToTable("reconciliation_batches", table => table.HasCheckConstraint(
            "ck_reconciliation_batches_status", EnumText.Check<BatchStatus>("status")));
        builder.HasKey(batch => batch.Id).HasName("pk_reconciliation_batches");
        builder.Property(batch => batch.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(batch => batch.ProviderCode).HasColumnName("provider_code").HasMaxLength(50);
        builder.Property(batch => batch.Day).HasColumnName("day");
        builder.Property(batch => batch.IsSimulated).HasColumnName("is_simulated");
        builder.Property(batch => batch.Status).HasColumnName("status").HasEnumText();
        builder.Property(batch => batch.CreatedAt).HasColumnName("created_at");
        builder.Property(batch => batch.AttemptCount).HasColumnName("attempt_count");
        builder.Property(batch => batch.NextActionAt).HasColumnName("next_action_at");
        builder.Property(batch => batch.FinishedAt).HasColumnName("finished_at");
        builder.Property(batch => batch.FailureReason).HasColumnName("failure_reason").HasMaxLength(100);
        builder.Property(batch => batch.EntryCount).HasColumnName("entry_count");
        builder.Property(batch => batch.MatchedCount).HasColumnName("matched_count");
        builder.Property(batch => batch.DiscrepancyCount).HasColumnName("discrepancy_count");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasIndex(batch => new { batch.ProviderCode, batch.Day })
            .HasDatabaseName("ix_reconciliation_batches_provider_code_day");
        builder.HasIndex(batch => new { batch.ProviderCode, batch.Day }, PendingIndex).IsUnique()
            .HasDatabaseName(PendingIndex).HasFilter("status = 'PENDING'");
        builder.HasIndex(batch => batch.NextActionAt)
            .HasDatabaseName("ix_reconciliation_batches_next_action_at").HasFilter("next_action_at IS NOT NULL");
    }
}
