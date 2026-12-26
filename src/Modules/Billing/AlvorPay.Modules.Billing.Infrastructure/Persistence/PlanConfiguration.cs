using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public const string CodeIndex = "ux_plans_code";

    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("plans", table =>
        {
            table.HasCheckConstraint("ck_plans_interval", EnumText.Check<BillingInterval>("interval"));
            table.HasCheckConstraint("ck_plans_amounts", "price_minor_units >= 0 AND tax_minor_units >= 0");
        });
        builder.HasKey(plan => plan.Id).HasName("pk_plans");
        builder.Property(plan => plan.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(plan => plan.Code).HasColumnName("code").HasMaxLength(Plan.MaxCodeLength);
        builder.Property(plan => plan.Name).HasColumnName("name").HasMaxLength(Plan.MaxNameLength);
        builder.Property(plan => plan.Description).HasColumnName("description")
            .HasMaxLength(Plan.MaxDescriptionLength);
        builder.Property(plan => plan.Interval).HasColumnName("interval").HasEnumText();
        builder.Property(plan => plan.PriceMinorUnits).HasColumnName("price_minor_units");
        builder.Property(plan => plan.TaxMinorUnits).HasColumnName("tax_minor_units");
        builder.Property(plan => plan.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3);
        builder.Property(plan => plan.CreatedAt).HasColumnName("created_at");
        builder.Property(plan => plan.RetiredAt).HasColumnName("retired_at");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasIndex(plan => plan.Code).IsUnique().HasDatabaseName(CodeIndex);
    }
}
