using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("invoices", table =>
        {
            table.HasCheckConstraint("ck_invoices_status", EnumText.Check<InvoiceStatus>("status"));
            table.HasCheckConstraint("ck_invoices_amounts", "net_minor_units >= 0 AND tax_minor_units >= 0");
        });
        builder.HasKey(invoice => invoice.Id).HasName("pk_invoices");
        builder.Property(invoice => invoice.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(invoice => invoice.MerchantId).HasColumnName("merchant_id");
        builder.Property(invoice => invoice.SubscriptionId).HasColumnName("subscription_id");
        builder.Property(invoice => invoice.PeriodStart).HasColumnName("period_start");
        builder.Property(invoice => invoice.PeriodEnd).HasColumnName("period_end");
        builder.Property(invoice => invoice.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3);
        builder.Property(invoice => invoice.Status).HasColumnName("status").HasEnumText();
        builder.Property(invoice => invoice.Number).HasColumnName("number").HasMaxLength(20);
        builder.Property(invoice => invoice.DueOn).HasColumnName("due_on");
        builder.Property(invoice => invoice.CreatedAt).HasColumnName("created_at");
        builder.Property(invoice => invoice.IssuedAt).HasColumnName("issued_at");
        builder.Property(invoice => invoice.NetMinorUnits).HasColumnName("net_minor_units");
        builder.Property(invoice => invoice.TaxMinorUnits).HasColumnName("tax_minor_units");
        builder.Ignore(invoice => invoice.TotalMinorUnits);
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<Subscription>().WithMany().HasForeignKey(invoice => invoice.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_invoices_subscriptions");
        builder.HasMany(invoice => invoice.Lines).WithOne().HasForeignKey(line => line.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_invoice_lines_invoices");
        builder.HasMany(invoice => invoice.Events).WithOne().HasForeignKey(change => change.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_invoice_events_invoices");
        builder.HasIndex(invoice => new { invoice.SubscriptionId, invoice.PeriodStart }).IsUnique()
            .HasDatabaseName("ux_invoices_subscription_id_period_start");
        builder.HasIndex(invoice => invoice.Number).IsUnique().HasDatabaseName("ux_invoices_number");
        builder.HasIndex(invoice => new { invoice.MerchantId, invoice.Id })
            .HasDatabaseName("ix_invoices_merchant_id_id");
    }
}
