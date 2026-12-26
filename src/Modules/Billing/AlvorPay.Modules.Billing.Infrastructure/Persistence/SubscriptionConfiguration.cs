using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public const string ActiveIndex = "ux_subscriptions_active_merchant_id";

    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("subscriptions", table => table.HasCheckConstraint(
            "ck_subscriptions_interval", EnumText.Check<BillingInterval>("interval")));
        builder.HasKey(subscription => subscription.Id).HasName("pk_subscriptions");
        builder.Property(subscription => subscription.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(subscription => subscription.MerchantId).HasColumnName("merchant_id");
        builder.Property(subscription => subscription.PlanId).HasColumnName("plan_id");
        builder.Property(subscription => subscription.Interval).HasColumnName("interval").HasEnumText();
        builder.Property(subscription => subscription.StartsOn).HasColumnName("starts_on");
        builder.Property(subscription => subscription.BilledPeriods).HasColumnName("billed_periods");
        builder.Property(subscription => subscription.NextPeriodStart).HasColumnName("next_period_start");
        builder.Property(subscription => subscription.CreatedAt).HasColumnName("created_at");
        builder.Property(subscription => subscription.CancelledAt).HasColumnName("cancelled_at");
        builder.Property(subscription => subscription.EndsOn).HasColumnName("ends_on");
        builder.Property<uint>("Version").IsRowVersion();
        builder.HasOne<Plan>().WithMany().HasForeignKey(subscription => subscription.PlanId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_subscriptions_plans");
        builder.HasIndex(subscription => subscription.PlanId).HasDatabaseName("ix_subscriptions_plan_id");
        builder.HasIndex(subscription => subscription.MerchantId).IsUnique()
            .HasDatabaseName(ActiveIndex).HasFilter("cancelled_at IS NULL");
        builder.HasIndex(subscription => subscription.NextPeriodStart)
            .HasDatabaseName("ix_subscriptions_next_period_start").HasFilter("next_period_start IS NOT NULL");
    }
}
