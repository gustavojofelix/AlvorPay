using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class PaymentTransitionConfiguration : IEntityTypeConfiguration<PaymentTransition>
{
    public void Configure(EntityTypeBuilder<PaymentTransition> builder)
    {
        builder.ToTable("payment_transitions");
        builder.HasKey(transition => transition.Id).HasName("pk_payment_transitions");
        builder.Property(transition => transition.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(transition => transition.PaymentId).HasColumnName("payment_id");
        builder.Property(transition => transition.MerchantId).HasColumnName("merchant_id");
        builder.Property(transition => transition.FromStatus).HasColumnName("from_status").HasEnumText();
        builder.Property(transition => transition.ToStatus).HasColumnName("to_status").HasEnumText();
        builder.Property(transition => transition.Source).HasColumnName("source").HasEnumText();
        builder.Property(transition => transition.Reason).HasColumnName("reason").HasMaxLength(100);
        builder.Property(transition => transition.TraceId).HasColumnName("trace_id").HasMaxLength(32);
        builder.Property(transition => transition.OccurredAt).HasColumnName("occurred_at");
        builder.HasIndex(transition => transition.PaymentId).HasDatabaseName("ix_payment_transitions_payment_id");
    }
}
