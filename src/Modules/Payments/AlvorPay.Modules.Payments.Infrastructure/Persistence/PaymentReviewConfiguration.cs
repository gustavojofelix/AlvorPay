using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class PaymentReviewConfiguration : IEntityTypeConfiguration<PaymentReview>
{
    public void Configure(EntityTypeBuilder<PaymentReview> builder)
    {
        builder.ToTable("payment_reviews", table => table.HasCheckConstraint(
            "ck_payment_reviews_reason", EnumText.Check<ReviewReason>("reason")));
        builder.HasKey(review => review.Id).HasName("pk_payment_reviews");
        builder.Property(review => review.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(review => review.PaymentId).HasColumnName("payment_id");
        builder.Property(review => review.MerchantId).HasColumnName("merchant_id");
        builder.Property(review => review.Reason).HasColumnName("reason").HasEnumText();
        builder.Property(review => review.Details).HasColumnName("details").HasMaxLength(1000);
        builder.Property(review => review.OpenedAt).HasColumnName("opened_at");
        builder.Property(review => review.ClosedAt).HasColumnName("closed_at");
        builder.Property(review => review.Resolution).HasColumnName("resolution")
            .HasMaxLength(PaymentReview.MaxResolutionLength);
        builder.HasIndex(review => new { review.PaymentId, review.Reason }).IsUnique()
            .HasDatabaseName("ux_payment_reviews_open").HasFilter("closed_at IS NULL");
    }
}
