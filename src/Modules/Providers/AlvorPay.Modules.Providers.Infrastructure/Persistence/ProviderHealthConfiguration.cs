using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Providers.Infrastructure.Persistence;

internal sealed class ProviderHealthConfiguration : IEntityTypeConfiguration<ProviderHealth>
{
    public void Configure(EntityTypeBuilder<ProviderHealth> builder)
    {
        builder.ToTable("provider_health");
        builder.HasKey(health => health.Code).HasName("pk_provider_health");
        builder.Property(health => health.Code).HasColumnName("code").HasMaxLength(40);
        builder.Property(health => health.LastAnswerAt).HasColumnName("last_answer_at");
        builder.Property(health => health.LastFaultAt).HasColumnName("last_fault_at");
        builder.Property(health => health.ConsecutiveFaults).HasColumnName("consecutive_faults");
        builder.Ignore(health => health.Status);
    }
}
