using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public const int MaxReferenceLength = 100;
    public const string ProviderReferenceIndex = "ux_payments_provider_reference";

    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments", table =>
        {
            table.HasCheckConstraint("ck_payments_amount", "amount_minor_units > 0");
            table.HasCheckConstraint("ck_payments_currency", "currency ~ '^[A-Z]{3}$'");
            table.HasCheckConstraint("ck_payments_status", EnumText.Check<PaymentStatus>("status"));
            table.HasCheckConstraint("ck_payments_method", EnumText.Check<PaymentMethod>("method"));
            table.HasCheckConstraint("ck_payments_settlement", EnumText.Check<SettlementStatus>("settlement_status"));
            table.HasCheckConstraint(
                "ck_payments_refunds",
                "refunded_minor_units >= 0 AND refunded_minor_units <= reserved_refund_minor_units "
                + "AND reserved_refund_minor_units <= amount_minor_units");
        });
        builder.HasKey(payment => payment.Id).HasName("pk_payments");
        builder.Property(payment => payment.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(payment => payment.MerchantId).HasColumnName("merchant_id");
        builder.Property(payment => payment.ApplicationId).HasColumnName("application_id");
        builder.Property(payment => payment.MerchantReference).HasColumnName("merchant_reference")
            .HasMaxLength(MaxReferenceLength);
        builder.Property(payment => payment.AmountMinorUnits).HasColumnName("amount_minor_units");
        builder.Property(payment => payment.CurrencyCode).HasColumnName("currency")
            .HasColumnType("character(3)");
        builder.Ignore(payment => payment.Amount);
        builder.Property(payment => payment.Method).HasColumnName("method").HasEnumText();
        builder.Property(payment => payment.CustomerPhoneNumber).HasColumnName("customer_phone_number")
            .HasMaxLength(20);
        builder.Property(payment => payment.ProviderCode).HasColumnName("provider_code").HasMaxLength(40);
        builder.Property(payment => payment.ProviderReference).HasColumnName("provider_reference")
            .HasMaxLength(200);
        builder.Property(payment => payment.Status).HasColumnName("status").HasEnumText();
        builder.Property(payment => payment.FailureReason).HasColumnName("failure_reason").HasMaxLength(100);
        builder.Property(payment => payment.CreatedAt).HasColumnName("created_at");
        builder.Property(payment => payment.UpdatedAt).HasColumnName("updated_at");
        builder.Property(payment => payment.ExpiresAt).HasColumnName("expires_at");
        builder.Property(payment => payment.NextActionAt).HasColumnName("next_action_at");
        builder.Property(payment => payment.CheckCount).HasColumnName("check_count");
        builder.Property(payment => payment.CheckoutSessionId).HasColumnName("checkout_session_id");
        builder.Property(payment => payment.Settlement).HasColumnName("settlement_status").HasEnumText();
        builder.Property(payment => payment.CancelRequestedAt).HasColumnName("cancel_requested_at");
        builder.Property(payment => payment.CancelSentAt).HasColumnName("cancel_sent_at");
        builder.Property(payment => payment.ReservedRefundMinorUnits).HasColumnName("reserved_refund_minor_units");
        builder.Property(payment => payment.RefundedMinorUnits).HasColumnName("refunded_minor_units");
        builder.Ignore(payment => payment.RefundableMinorUnits);
        builder.ComplexProperty(payment => payment.Details, details => details.MapPaymentDetails());
        builder.Property<uint>("Version").IsRowVersion();

        builder.HasMany(payment => payment.Attempts).WithOne().HasForeignKey(attempt => attempt.PaymentId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_payment_attempts_payments");
        builder.HasMany(payment => payment.Transitions).WithOne().HasForeignKey(transition => transition.PaymentId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_payment_transitions_payments");
        builder.HasMany(payment => payment.Reviews).WithOne().HasForeignKey(review => review.PaymentId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_payment_reviews_payments");

        builder.HasOne<CheckoutSession>().WithMany().HasForeignKey(payment => payment.CheckoutSessionId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_payments_checkout_sessions");

        // Whatever the code does, a customer can never have two payments under way for one checkout.
        builder.HasIndex(payment => payment.CheckoutSessionId).IsUnique()
            .HasDatabaseName("ux_payments_checkout_session_open")
            .HasFilter("checkout_session_id IS NOT NULL AND status IN ('CREATED', 'PENDING', 'PROCESSING', 'SUCCEEDED')");
        builder.HasIndex(payment => new { payment.MerchantId, payment.CreatedAt })
            .HasDatabaseName("ix_payments_merchant_id_created_at");
        builder.HasIndex(payment => new { payment.ApplicationId, payment.Id }).IsDescending(false, true)
            .HasDatabaseName("ix_payments_application_id_id");
        builder.HasIndex(payment => new { payment.ApplicationId, payment.MerchantReference })
            .HasDatabaseName("ix_payments_application_id_merchant_reference");
        builder.HasIndex(payment => new { payment.ProviderCode, payment.ProviderReference }).IsUnique()
            .HasDatabaseName(ProviderReferenceIndex).HasFilter("provider_reference IS NOT NULL");
        builder.HasIndex(payment => payment.NextActionAt)
            .HasDatabaseName("ix_payments_next_action_at").HasFilter("next_action_at IS NOT NULL");
    }
}
