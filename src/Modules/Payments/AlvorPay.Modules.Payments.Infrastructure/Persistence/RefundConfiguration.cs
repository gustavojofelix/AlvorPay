using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.ToTable("refunds", table =>
        {
            table.HasCheckConstraint("ck_refunds_amount", "amount_minor_units > 0");
            table.HasCheckConstraint("ck_refunds_currency", "currency ~ '^[A-Z]{3}$'");
            table.HasCheckConstraint("ck_refunds_status", EnumText.Check<RefundStatus>("status"));
        });
        builder.HasKey(refund => refund.Id).HasName("pk_refunds");
        builder.Property(refund => refund.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(refund => refund.PaymentId).HasColumnName("payment_id");
        builder.Property(refund => refund.MerchantId).HasColumnName("merchant_id");
        builder.Property(refund => refund.ApplicationId).HasColumnName("application_id");
        builder.Property(refund => refund.AmountMinorUnits).HasColumnName("amount_minor_units");
        builder.Ignore(refund => refund.Amount);
        builder.Property(refund => refund.CurrencyCode).HasColumnName("currency").HasColumnType("character(3)");
        builder.Property(refund => refund.Reason).HasColumnName("reason").HasMaxLength(Refund.MaxReasonLength);
        builder.Property(refund => refund.ProviderCode).HasColumnName("provider_code").HasMaxLength(40);
        builder.Property(refund => refund.Reference).HasColumnName("reference").HasMaxLength(40);
        builder.Property(refund => refund.ProviderReference).HasColumnName("provider_reference").HasMaxLength(200);
        builder.Property(refund => refund.Status).HasColumnName("status").HasEnumText();
        builder.Property(refund => refund.FailureReason).HasColumnName("failure_reason").HasMaxLength(100);
        builder.Property(refund => refund.CreatedAt).HasColumnName("created_at");
        builder.Property(refund => refund.UpdatedAt).HasColumnName("updated_at");
        builder.Property(refund => refund.SubmittedAt).HasColumnName("submitted_at");
        builder.Property(refund => refund.NextActionAt).HasColumnName("next_action_at");
        builder.Property(refund => refund.CheckCount).HasColumnName("check_count");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<Payment>().WithMany().HasForeignKey(refund => refund.PaymentId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_refunds_payments");
        builder.HasMany(refund => refund.Transitions).WithOne().HasForeignKey(transition => transition.RefundId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_refund_transitions_refunds");
        builder.HasIndex(refund => refund.PaymentId).HasDatabaseName("ix_refunds_payment_id");
        builder.HasIndex(refund => refund.Reference).IsUnique().HasDatabaseName("ux_refunds_reference");
        builder.HasIndex(refund => new { refund.MerchantId, refund.Id }).IsDescending(false, true)
            .HasDatabaseName("ix_refunds_merchant_id_id");
        builder.HasIndex(refund => refund.NextActionAt)
            .HasDatabaseName("ix_refunds_next_action_at").HasFilter("next_action_at IS NOT NULL");
    }
}
