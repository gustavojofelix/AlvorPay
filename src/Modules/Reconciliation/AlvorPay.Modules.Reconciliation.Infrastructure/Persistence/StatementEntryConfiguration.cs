using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;

internal sealed class StatementEntryConfiguration : IEntityTypeConfiguration<StatementEntry>
{
    public void Configure(EntityTypeBuilder<StatementEntry> builder)
    {
        builder.ToTable("statement_entries", table => table.HasCheckConstraint(
            "ck_statement_entries_kind", EnumText.Check<ItemKind>("kind")));
        builder.HasKey(entry => entry.Id).HasName("pk_statement_entries");
        builder.Property(entry => entry.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(entry => entry.BatchId).HasColumnName("batch_id");
        builder.Property(entry => entry.EntryId).HasColumnName("entry_id").HasMaxLength(200);
        builder.Property(entry => entry.Kind).HasColumnName("kind").HasEnumText();
        builder.Property(entry => entry.Reference).HasColumnName("reference").HasMaxLength(200);
        builder.Property(entry => entry.ProviderReference).HasColumnName("provider_reference").HasMaxLength(200);
        builder.Property(entry => entry.AmountMinorUnits).HasColumnName("amount_minor_units");
        builder.Property(entry => entry.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3);
        builder.Property(entry => entry.OccurredAt).HasColumnName("occurred_at");
        builder.HasOne<ReconciliationBatch>().WithMany().HasForeignKey(entry => entry.BatchId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_statement_entries_reconciliation_batches");
        builder.HasIndex(entry => entry.BatchId).HasDatabaseName("ix_statement_entries_batch_id");
    }
}
