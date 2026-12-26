using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> builder)
    {
        builder.ToTable("merchants", table =>
        {
            table.HasCheckConstraint("ck_merchants_status", "status IN ('ACTIVE', 'SUSPENDED')");
            table.HasCheckConstraint("ck_merchants_verification", EnumText.Check<VerificationStatus>("verification"));
            table.HasCheckConstraint(
                "ck_merchants_limits", "min_amount > 0 AND max_amount > 0 AND daily_amount > 0");
            string methods = string.Join(", ", PaymentMethods.All.Select(method => $"'{method}'"));
            table.HasCheckConstraint("ck_merchants_payment_methods", $"payment_methods <@ ARRAY[{methods}]::text[]");
        });
        builder.HasKey(merchant => merchant.Id).HasName("pk_merchants");
        builder.Property(merchant => merchant.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(merchant => merchant.Name).HasColumnName("name").HasMaxLength(Merchant.MaxNameLength);
        builder.Property(merchant => merchant.Status).HasColumnName("status").HasMaxLength(20)
            .HasConversion(status => status.ToString().ToUpperInvariant(), text => Enum.Parse<MerchantStatus>(text, true));
        builder.PrimitiveCollection(merchant => merchant.PaymentMethods).HasColumnName("payment_methods")
            .HasColumnType("text[]").HasDefaultValueSql("'{}'");
        builder.ComplexProperty(merchant => merchant.Profile, profile =>
        {
            profile.Property(row => row.LegalName).HasColumnName("legal_name")
                .HasMaxLength(MerchantProfile.MaxNameLength);
            profile.Property(row => row.TaxNumber).HasColumnName("tax_number").HasMaxLength(20);
            profile.Property(row => row.Address).HasColumnName("address")
                .HasMaxLength(MerchantProfile.MaxAddressLength);
            profile.Property(row => row.Website).HasColumnName("website")
                .HasMaxLength(MerchantProfile.MaxAddressLength);
            profile.Property(row => row.ContactName).HasColumnName("contact_name")
                .HasMaxLength(MerchantProfile.MaxNameLength);
            profile.Property(row => row.ContactEmail).HasColumnName("contact_email")
                .HasMaxLength(MerchantProfile.MaxEmailLength);
            profile.Property(row => row.ContactPhone).HasColumnName("contact_phone").HasMaxLength(20);
        });
        builder.ComplexProperty(merchant => merchant.Limits, limits =>
        {
            limits.Property(row => row.MinAmount).HasColumnName("min_amount");
            limits.Property(row => row.MaxAmount).HasColumnName("max_amount");
            limits.Property(row => row.DailyAmount).HasColumnName("daily_amount");
        });
        builder.Property(merchant => merchant.Verification).HasColumnName("verification").HasEnumText();
        builder.Property(merchant => merchant.VerificationNote).HasColumnName("verification_note")
            .HasMaxLength(Merchant.MaxNoteLength);
        builder.Property(merchant => merchant.CreatedAt).HasColumnName("created_at");
        builder.Property(merchant => merchant.UpdatedAt).HasColumnName("updated_at");
        builder.Property<uint>("Version").IsRowVersion();
    }
}
