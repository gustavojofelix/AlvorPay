using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

internal sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("user_sessions");
        builder.HasKey(session => session.Id).HasName("pk_user_sessions");
        builder.Property(session => session.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(session => session.UserId).HasColumnName("user_id");
        builder.Property(session => session.TokenHash).HasColumnName("token_hash");
        builder.Property(session => session.CreatedAt).HasColumnName("created_at");
        builder.Property(session => session.LastSeenAt).HasColumnName("last_seen_at");
        builder.Property(session => session.SecondFactorAt).HasColumnName("second_factor_at");
        builder.Property(session => session.EndedAt).HasColumnName("ended_at");
        builder.HasOne<User>().WithMany().HasForeignKey(session => session.UserId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_user_sessions_users");
        builder.HasIndex(session => session.TokenHash).IsUnique().HasDatabaseName("ux_user_sessions_token_hash");
        builder.HasIndex(session => session.UserId).HasDatabaseName("ix_user_sessions_user_id");
    }
}
