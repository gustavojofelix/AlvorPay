using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class ProviderCallbackConfiguration : IEntityTypeConfiguration<ProviderCallbackRecord>
{
    public void Configure(EntityTypeBuilder<ProviderCallbackRecord> builder)
    {
        builder.ToTable("provider_callbacks", table => table.HasCheckConstraint(
            "ck_provider_callbacks_outcome", EnumText.Check<PaymentOutcome>("outcome")));
        builder.HasKey(record => new { record.ProviderCode, record.EventId }).HasName("pk_provider_callbacks");
        builder.Property(record => record.ProviderCode).HasColumnName("provider_code").HasMaxLength(40);
        builder.Property(record => record.EventId).HasColumnName("event_id").HasMaxLength(200);
        builder.Property(record => record.PaymentId).HasColumnName("payment_id");
        builder.Property(record => record.Outcome).HasColumnName("outcome").HasEnumText();
        builder.Property(record => record.ReceivedAt).HasColumnName("received_at");
        builder.HasOne<Payment>().WithMany().HasForeignKey(record => record.PaymentId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_provider_callbacks_payments");
        builder.HasIndex(record => record.PaymentId).HasDatabaseName("ix_provider_callbacks_payment_id");
    }
}
