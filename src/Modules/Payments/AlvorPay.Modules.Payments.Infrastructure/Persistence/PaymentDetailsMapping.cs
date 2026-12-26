using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

/// <summary>The same columns in every table that has payment details.</summary>
internal static class PaymentDetailsMapping
{
    public static void MapPaymentDetails(this ComplexPropertyBuilder<PaymentDetails> builder)
    {
        builder.Property(details => details.Description).HasColumnName("description")
            .HasMaxLength(PaymentDetails.MaxDescriptionLength);
        builder.Property(details => details.CustomerName).HasColumnName("customer_name")
            .HasMaxLength(PaymentDetails.MaxNameLength);
        builder.Property(details => details.CustomerEmail).HasColumnName("customer_email")
            .HasMaxLength(PaymentDetails.MaxEmailLength);
        builder.Property(details => details.ReturnUrl).HasColumnName("return_url")
            .HasMaxLength(PaymentDetails.MaxUrlLength);
        builder.Property(details => details.CancelUrl).HasColumnName("cancel_url")
            .HasMaxLength(PaymentDetails.MaxUrlLength);
        builder.Property(details => details.Metadata).HasColumnName("metadata").HasColumnType("jsonb");
    }
}
