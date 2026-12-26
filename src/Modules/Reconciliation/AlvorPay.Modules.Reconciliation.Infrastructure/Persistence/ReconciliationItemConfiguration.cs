using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;

internal sealed class ReconciliationItemConfiguration : IEntityTypeConfiguration<ReconciliationItem>
{
    public void Configure(EntityTypeBuilder<ReconciliationItem> builder)
    {
        builder.ToTable("reconciliation_items", table =>
        {
            table.HasCheckConstraint("ck_reconciliation_items_finding", EnumText.Check<MatchResult>("finding"));
            table.HasCheckConstraint("ck_reconciliation_items_kind", EnumText.Check<ItemKind>("kind"));
        });
        builder.HasKey(item => item.Id).HasName("pk_reconciliation_items");
        builder.Property(item => item.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(item => item.BatchId).HasColumnName("batch_id");
        builder.Property(item => item.Finding).HasColumnName("finding").HasEnumText();
        builder.Property(item => item.Kind).HasColumnName("kind").HasEnumText();
        builder.Property(item => item.Reference).HasColumnName("reference").HasMaxLength(200);
        builder.Property(item => item.StatementEntryId).HasColumnName("statement_entry_id");
        builder.Property(item => item.MerchantId).HasColumnName("merchant_id");
        builder.Property(item => item.PaymentId).HasColumnName("payment_id");
        builder.Property(item => item.RefundId).HasColumnName("refund_id");
        builder.Property(item => item.ExpectedMinorUnits).HasColumnName("expected_minor_units");
        builder.Property(item => item.ExpectedCurrency).HasColumnName("expected_currency").HasMaxLength(3);
        builder.Property(item => item.ExpectedStatus).HasColumnName("expected_status").HasMaxLength(40);
        builder.Property(item => item.ReportedMinorUnits).HasColumnName("reported_minor_units");
        builder.Property(item => item.ReportedCurrency).HasColumnName("reported_currency").HasMaxLength(3);
        builder.Property(item => item.ResolvedAt).HasColumnName("resolved_at");
        builder.Property(item => item.ResolvedBy).HasColumnName("resolved_by").HasMaxLength(200);
        builder.Property(item => item.Resolution).HasColumnName("resolution")
            .HasMaxLength(ReconciliationItem.MaxResolutionLength);
        builder.Ignore(item => item.IsOpen);
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<ReconciliationBatch>().WithMany().HasForeignKey(item => item.BatchId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_reconciliation_items_reconciliation_batches");
        builder.HasOne<StatementEntry>().WithMany().HasForeignKey(item => item.StatementEntryId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_reconciliation_items_statement_entries");
        builder.HasIndex(item => new { item.BatchId, item.Id })
            .HasDatabaseName("ix_reconciliation_items_batch_id_id");
        builder.HasIndex(item => item.StatementEntryId)
            .HasDatabaseName("ix_reconciliation_items_statement_entry_id");
        builder.HasIndex(item => item.PaymentId).HasDatabaseName("ix_reconciliation_items_payment_id");
        builder.HasIndex(item => item.Id, "ix_reconciliation_items_open")
            .HasDatabaseName("ix_reconciliation_items_open")
            .HasFilter("finding <> 'MATCHED' AND resolved_at IS NULL");
    }
}
