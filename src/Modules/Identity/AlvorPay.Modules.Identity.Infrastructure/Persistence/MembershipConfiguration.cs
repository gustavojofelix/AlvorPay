using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

internal sealed class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public const string ActiveIndex = "ux_memberships_active";

    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("memberships", table => table.HasCheckConstraint(
            "ck_memberships_role", EnumText.Check<MerchantRole>("role")));
        builder.HasKey(membership => membership.Id).HasName("pk_memberships");
        builder.Property(membership => membership.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(membership => membership.UserId).HasColumnName("user_id");
        builder.Property(membership => membership.MerchantId).HasColumnName("merchant_id");
        builder.Property(membership => membership.Role).HasColumnName("role").HasEnumText();
        builder.Property(membership => membership.CreatedAt).HasColumnName("created_at");
        builder.Property(membership => membership.RemovedAt).HasColumnName("removed_at");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<User>().WithMany().HasForeignKey(membership => membership.UserId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_memberships_users");
        builder.HasIndex(membership => new { membership.UserId, membership.MerchantId }).IsUnique()
            .HasDatabaseName(ActiveIndex).HasFilter("removed_at IS NULL");
        builder.HasIndex(membership => membership.MerchantId).HasDatabaseName("ix_memberships_merchant_id");
    }
}
