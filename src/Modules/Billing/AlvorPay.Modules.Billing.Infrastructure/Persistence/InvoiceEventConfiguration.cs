using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class InvoiceEventConfiguration : IEntityTypeConfiguration<InvoiceEvent>
{
    public void Configure(EntityTypeBuilder<InvoiceEvent> builder)
    {
        builder.ToTable("invoice_events", table => table.HasCheckConstraint(
            "ck_invoice_events_to_status", EnumText.Check<InvoiceStatus>("to_status")));
        builder.HasKey(change => change.Id).HasName("pk_invoice_events");
        builder.Property(change => change.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(change => change.InvoiceId).HasColumnName("invoice_id");
        builder.Property(change => change.MerchantId).HasColumnName("merchant_id");
        builder.Property(change => change.ToStatus).HasColumnName("to_status").HasEnumText();
        builder.Property(change => change.Note).HasColumnName("note").HasMaxLength(InvoiceEvent.MaxNoteLength);
        builder.Property(change => change.Actor).HasColumnName("actor").HasMaxLength(200);
        builder.Property(change => change.OccurredAt).HasColumnName("occurred_at");
        builder.HasIndex(change => change.InvoiceId).HasDatabaseName("ix_invoice_events_invoice_id");
    }
}
