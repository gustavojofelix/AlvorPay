using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class CheckoutSessionConfiguration : IEntityTypeConfiguration<CheckoutSession>
{
    public void Configure(EntityTypeBuilder<CheckoutSession> builder)
    {
        builder.ToTable("checkout_sessions", table =>
        {
            table.HasCheckConstraint("ck_checkout_sessions_amount", "amount_minor_units > 0");
            table.HasCheckConstraint("ck_checkout_sessions_currency", "currency ~ '^[A-Z]{3}$'");
        });
        builder.HasKey(session => session.Id).HasName("pk_checkout_sessions");
        builder.Property(session => session.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(session => session.MerchantId).HasColumnName("merchant_id");
        builder.Property(session => session.ApplicationId).HasColumnName("application_id");
        builder.Property(session => session.MerchantReference).HasColumnName("merchant_reference")
            .HasMaxLength(PaymentConfiguration.MaxReferenceLength);
        builder.Property(session => session.AmountMinorUnits).HasColumnName("amount_minor_units");
        builder.Property(session => session.CurrencyCode).HasColumnName("currency").HasColumnType("character(3)");
        builder.PrimitiveCollection(session => session.Methods).HasColumnName("methods").HasColumnType("text[]");
        builder.ComplexProperty(session => session.Details, details => details.MapPaymentDetails());
        builder.Property(session => session.CreatedAt).HasColumnName("created_at");
        builder.Property(session => session.ExpiresAt).HasColumnName("expires_at");
        builder.HasIndex(session => new { session.ApplicationId, session.CreatedAt })
            .HasDatabaseName("ix_checkout_sessions_application_id_created_at");
    }
}
