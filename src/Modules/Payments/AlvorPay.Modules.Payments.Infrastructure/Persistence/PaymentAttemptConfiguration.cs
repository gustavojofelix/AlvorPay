using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class PaymentAttemptConfiguration : IEntityTypeConfiguration<PaymentAttempt>
{
    public void Configure(EntityTypeBuilder<PaymentAttempt> builder)
    {
        builder.ToTable("payment_attempts", table => table.HasCheckConstraint(
            "ck_payment_attempts_outcome", EnumText.Check<PaymentOutcome>("outcome")));
        builder.HasKey(attempt => attempt.Id).HasName("pk_payment_attempts");
        builder.Property(attempt => attempt.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(attempt => attempt.PaymentId).HasColumnName("payment_id");
        builder.Property(attempt => attempt.MerchantId).HasColumnName("merchant_id");
        builder.Property(attempt => attempt.ProviderCode).HasColumnName("provider_code").HasMaxLength(40);
        builder.Property(attempt => attempt.Reference).HasColumnName("reference").HasMaxLength(40);
        builder.Property(attempt => attempt.StartedAt).HasColumnName("started_at");
        builder.Property(attempt => attempt.AnsweredAt).HasColumnName("answered_at");
        builder.Property(attempt => attempt.Outcome).HasColumnName("outcome").HasEnumText();
        builder.HasIndex(attempt => attempt.Reference).IsUnique().HasDatabaseName("ux_payment_attempts_reference");

        // One submission for each payment, whatever the code does. Allowing a second one needs a decision.
        builder.HasIndex(attempt => attempt.PaymentId).IsUnique().HasDatabaseName("ux_payment_attempts_payment_id");
    }
}
