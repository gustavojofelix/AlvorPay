using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> builder)
    {
        builder.ToTable("merchants", table => table.HasCheckConstraint(
            "ck_merchants_status", "status IN ('ACTIVE', 'SUSPENDED')"));
        builder.HasKey(merchant => merchant.Id).HasName("pk_merchants");
        builder.Property(merchant => merchant.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(merchant => merchant.Name).HasColumnName("name").HasMaxLength(Merchant.MaxNameLength);
        builder.Property(merchant => merchant.Status).HasColumnName("status").HasMaxLength(20)
            .HasConversion(status => status.ToString().ToUpperInvariant(), text => Enum.Parse<MerchantStatus>(text, true));
        builder.Property(merchant => merchant.CreatedAt).HasColumnName("created_at");
        builder.Property(merchant => merchant.UpdatedAt).HasColumnName("updated_at");
        builder.Property<uint>("Version").IsRowVersion();
    }
}
