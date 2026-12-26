using AlvorPay.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class InvoiceLineConfiguration : IEntityTypeConfiguration<InvoiceLine>
{
    public void Configure(EntityTypeBuilder<InvoiceLine> builder)
    {
        builder.ToTable("invoice_lines", table => table.HasCheckConstraint(
            "ck_invoice_lines_amounts", "quantity > 0 AND unit_price_minor_units >= 0 AND tax_minor_units >= 0"));
        builder.HasKey(line => line.Id).HasName("pk_invoice_lines");
        builder.Property(line => line.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(line => line.InvoiceId).HasColumnName("invoice_id");
        builder.Property(line => line.MerchantId).HasColumnName("merchant_id");
        builder.Property(line => line.Position).HasColumnName("position");
        builder.Property(line => line.Description).HasColumnName("description")
            .HasMaxLength(InvoiceLine.MaxDescriptionLength);
        builder.Property(line => line.Quantity).HasColumnName("quantity");
        builder.Property(line => line.UnitPriceMinorUnits).HasColumnName("unit_price_minor_units");
        builder.Property(line => line.TaxMinorUnits).HasColumnName("tax_minor_units");
        builder.Ignore(line => line.NetMinorUnits);
        builder.HasIndex(line => new { line.InvoiceId, line.Position }).IsUnique()
            .HasDatabaseName("ux_invoice_lines_invoice_id_position");
    }
}
