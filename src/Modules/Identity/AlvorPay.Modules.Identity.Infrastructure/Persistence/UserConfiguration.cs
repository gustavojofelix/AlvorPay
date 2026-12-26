using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public const string EmailIndex = "ux_users_normalized_email";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", table => table.HasCheckConstraint(
            "ck_users_staff_role", EnumText.Check<StaffRole>("staff_role")));
        builder.HasKey(user => user.Id).HasName("pk_users");
        builder.Property(user => user.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(user => user.Name).HasColumnName("name").HasMaxLength(User.MaxNameLength);
        builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(User.MaxEmailLength);
        builder.Property(user => user.NormalizedEmail).HasColumnName("normalized_email")
            .HasMaxLength(User.MaxEmailLength);
        builder.Property(user => user.EmailConfirmedAt).HasColumnName("email_confirmed_at");
        builder.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(500);
        builder.Property(user => user.SecurityStamp).HasColumnName("security_stamp").HasMaxLength(100);
        builder.Property(user => user.FailedSignIns).HasColumnName("failed_sign_ins");
        builder.Property(user => user.LockedUntil).HasColumnName("locked_until");
        builder.Property(user => user.EncryptedAuthenticatorKey).HasColumnName("encrypted_authenticator_key");
        builder.Property(user => user.IsTwoFactorEnabled).HasColumnName("is_two_factor_enabled");
        builder.Property(user => user.LastAuthenticatorStep).HasColumnName("last_authenticator_step");
        builder.Property(user => user.StaffRole).HasColumnName("staff_role").HasEnumText();
        builder.Property(user => user.DisabledAt).HasColumnName("disabled_at");
        builder.Property(user => user.CreatedAt).HasColumnName("created_at");
        builder.Property(user => user.UpdatedAt).HasColumnName("updated_at");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasMany(user => user.RecoveryCodes).WithOne().HasForeignKey(code => code.UserId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_recovery_codes_users");
        builder.HasIndex(user => user.NormalizedEmail).IsUnique().HasDatabaseName(EmailIndex);
    }
}
