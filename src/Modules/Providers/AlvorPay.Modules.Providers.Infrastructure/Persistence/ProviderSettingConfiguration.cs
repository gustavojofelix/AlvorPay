using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Providers.Infrastructure.Persistence;

internal sealed class ProviderSettingConfiguration : IEntityTypeConfiguration<ProviderSetting>
{
    public const int MaxNoteLength = 500;

    public void Configure(EntityTypeBuilder<ProviderSetting> builder)
    {
        builder.ToTable("provider_settings");
        builder.HasKey(setting => setting.Code).HasName("pk_provider_settings");
        builder.Property(setting => setting.Code).HasColumnName("code").HasMaxLength(40);
        builder.Property(setting => setting.IsEnabled).HasColumnName("is_enabled");
        builder.Property(setting => setting.Note).HasColumnName("note").HasMaxLength(MaxNoteLength);
        builder.Property(setting => setting.UpdatedAt).HasColumnName("updated_at");
        builder.Property<uint>("Version").IsRowVersion();
    }
}
