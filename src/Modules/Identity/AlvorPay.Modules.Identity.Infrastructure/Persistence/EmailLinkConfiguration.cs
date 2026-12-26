using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

internal sealed class EmailLinkConfiguration : IEntityTypeConfiguration<EmailLink>
{
    public void Configure(EntityTypeBuilder<EmailLink> builder)
    {
        builder.ToTable("email_links", table => table.HasCheckConstraint(
            "ck_email_links_purpose", EnumText.Check<LinkPurpose>("purpose")));
        builder.HasKey(link => link.Id).HasName("pk_email_links");
        builder.Property(link => link.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(link => link.UserId).HasColumnName("user_id");
        builder.Property(link => link.Purpose).HasColumnName("purpose").HasEnumText();
        builder.Property(link => link.TokenHash).HasColumnName("token_hash");
        builder.Property(link => link.CreatedAt).HasColumnName("created_at");
        builder.Property(link => link.ExpiresAt).HasColumnName("expires_at");
        builder.Property(link => link.SendAttempts).HasColumnName("send_attempts");
        builder.Property(link => link.NextSendAt).HasColumnName("next_send_at");
        builder.Property(link => link.SentAt).HasColumnName("sent_at");
        builder.Property(link => link.RetiredAt).HasColumnName("retired_at");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<User>().WithMany().HasForeignKey(link => link.UserId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_email_links_users");
        builder.HasIndex(link => link.TokenHash).IsUnique().HasDatabaseName("ux_email_links_token_hash");
        builder.HasIndex(link => link.UserId).HasDatabaseName("ix_email_links_user_id");
        builder.HasIndex(link => link.NextSendAt).HasDatabaseName("ix_email_links_next_send_at")
            .HasFilter("next_send_at IS NOT NULL");
    }
}
