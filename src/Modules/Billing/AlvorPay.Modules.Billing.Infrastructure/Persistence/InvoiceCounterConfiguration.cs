using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class InvoiceCounterConfiguration : IEntityTypeConfiguration<InvoiceCounter>
{
    public void Configure(EntityTypeBuilder<InvoiceCounter> builder)
    {
        builder.ToTable("invoice_counters");
        builder.HasKey(counter => counter.Year).HasName("pk_invoice_counters");
        builder.Property(counter => counter.Year).HasColumnName("year").ValueGeneratedNever();
        builder.Property(counter => counter.LastNumber).HasColumnName("last_number");
    }
}
