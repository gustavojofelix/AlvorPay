using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class RefundTransitionConfiguration : IEntityTypeConfiguration<RefundTransition>
{
    public void Configure(EntityTypeBuilder<RefundTransition> builder)
    {
        builder.ToTable("refund_transitions");
        builder.HasKey(transition => transition.Id).HasName("pk_refund_transitions");
        builder.Property(transition => transition.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(transition => transition.RefundId).HasColumnName("refund_id");
        builder.Property(transition => transition.MerchantId).HasColumnName("merchant_id");
        builder.Property(transition => transition.FromStatus).HasColumnName("from_status").HasEnumText();
        builder.Property(transition => transition.ToStatus).HasColumnName("to_status").HasEnumText();
        builder.Property(transition => transition.Reason).HasColumnName("reason").HasMaxLength(100);
        builder.Property(transition => transition.TraceId).HasColumnName("trace_id").HasMaxLength(32);
        builder.Property(transition => transition.OccurredAt).HasColumnName("occurred_at");
        builder.HasIndex(transition => transition.RefundId).HasDatabaseName("ix_refund_transitions_refund_id");
    }
}
