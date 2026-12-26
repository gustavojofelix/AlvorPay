using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class ApplicationConfiguration : IEntityTypeConfiguration<ApplicationEntity>
{
    public void Configure(EntityTypeBuilder<ApplicationEntity> builder)
    {
        builder.ToTable("applications", table =>
        {
            string methods = string.Join(", ", PaymentMethods.All.Select(method => $"'{method}'"));
            table.HasCheckConstraint("ck_applications_payment_methods", $"payment_methods <@ ARRAY[{methods}]::text[]");
        });
        builder.HasKey(application => application.Id).HasName("pk_applications");
        builder.Property(application => application.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(application => application.MerchantId).HasColumnName("merchant_id");
        builder.Property(application => application.Name).HasColumnName("name")
            .HasMaxLength(ApplicationEntity.MaxNameLength);
        builder.Property(application => application.Description).HasColumnName("description")
            .HasMaxLength(ApplicationEntity.MaxDescriptionLength);
        builder.Property(application => application.DisabledAt).HasColumnName("disabled_at");
        builder.PrimitiveCollection(application => application.PaymentMethods).HasColumnName("payment_methods")
            .HasColumnType("text[]").HasDefaultValueSql("'{}'");
        builder.Property(application => application.CreatedAt).HasColumnName("created_at");
        builder.Property(application => application.UpdatedAt).HasColumnName("updated_at");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<Merchant>().WithMany().HasForeignKey(application => application.MerchantId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_applications_merchants");
        builder.HasIndex(application => application.MerchantId).HasDatabaseName("ix_applications_merchant_id");
        builder.HasMany(application => application.Credentials).WithOne()
            .HasForeignKey(credential => credential.ApplicationId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_api_credentials_applications");
    }
}
