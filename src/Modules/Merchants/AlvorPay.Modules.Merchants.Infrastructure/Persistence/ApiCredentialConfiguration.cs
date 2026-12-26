using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class ApiCredentialConfiguration : IEntityTypeConfiguration<ApiCredential>
{
    public void Configure(EntityTypeBuilder<ApiCredential> builder)
    {
        builder.ToTable("api_credentials", table => table.HasCheckConstraint(
            "ck_api_credentials_environment", "environment IN ('SANDBOX', 'LIVE')"));
        builder.HasKey(credential => credential.Id).HasName("pk_api_credentials");
        builder.Property(credential => credential.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(credential => credential.MerchantId).HasColumnName("merchant_id");
        builder.Property(credential => credential.ApplicationId).HasColumnName("application_id");
        builder.Property(credential => credential.KeyId).HasColumnName("key_id").HasMaxLength(16);
        builder.Property(credential => credential.SecretHash).HasColumnName("secret_hash");
        builder.Property(credential => credential.Environment).HasColumnName("environment").HasMaxLength(20)
            .HasConversion(
                environment => environment.ToString().ToUpperInvariant(),
                text => Enum.Parse<CredentialEnvironment>(text, true));
        builder.PrimitiveCollection(credential => credential.Scopes).HasColumnName("scopes").HasColumnType("text[]");
        builder.Property(credential => credential.LastUsedAt).HasColumnName("last_used_at");
        builder.Property(credential => credential.CreatedAt).HasColumnName("created_at");
        builder.Property(credential => credential.RevokedAt).HasColumnName("revoked_at");
        builder.HasOne<Merchant>().WithMany().HasForeignKey(credential => credential.MerchantId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_api_credentials_merchants");
        builder.HasIndex(credential => credential.KeyId).IsUnique().HasDatabaseName("ux_api_credentials_key_id");
        builder.HasIndex(credential => credential.ApplicationId).HasDatabaseName("ix_api_credentials_application_id");
        builder.HasIndex(credential => credential.MerchantId).HasDatabaseName("ix_api_credentials_merchant_id");
    }
}
