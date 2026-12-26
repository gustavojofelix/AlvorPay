using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

internal sealed class RecoveryCodeConfiguration : IEntityTypeConfiguration<RecoveryCode>
{
    public void Configure(EntityTypeBuilder<RecoveryCode> builder)
    {
        builder.ToTable("recovery_codes");
        builder.HasKey(code => code.Id).HasName("pk_recovery_codes");
        builder.Property(code => code.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(code => code.UserId).HasColumnName("user_id");
        builder.Property(code => code.CodeHash).HasColumnName("code_hash");
        builder.Property(code => code.CreatedAt).HasColumnName("created_at");
        builder.Property(code => code.RetiredAt).HasColumnName("retired_at");
        builder.HasIndex(code => code.UserId).HasDatabaseName("ix_recovery_codes_user_id");
    }
}
