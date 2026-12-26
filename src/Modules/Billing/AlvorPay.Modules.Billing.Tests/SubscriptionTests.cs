using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Tests;

public sealed class SubscriptionTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 31, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = new(2026, 1, 31);

    [Fact]
    public void Monthly_periods_keep_the_day_even_after_a_short_month()
    {
        Subscription subscription = Start(BillingInterval.Monthly).Value;

        Assert.Equal((new DateOnly(2026, 1, 31), new DateOnly(2026, 2, 28)), subscription.BillNextPeriod());
        Assert.Equal((new DateOnly(2026, 2, 28), new DateOnly(2026, 3, 31)), subscription.BillNextPeriod());
    }

    [Fact]
    public void Yearly_periods_last_a_year() => Assert.Equal(
        (Today, new DateOnly(2027, 1, 31)), Start(BillingInterval.Yearly).Value.BillNextPeriod());

    [Fact]
    public void A_cancelled_subscription_runs_until_the_end_of_the_billed_period()
    {
        Subscription subscription = Start(BillingInterval.Monthly).Value;
        subscription.BillNextPeriod();

        Assert.True(subscription.Cancel(Now).IsSuccess);

        Assert.Equal(new DateOnly(2026, 2, 28), subscription.EndsOn);
        Assert.Null(subscription.NextPeriodStart);
        Assert.Equal(BillingErrors.AlreadyCancelled, subscription.Cancel(Now).Error);
        Assert.Throws<InvalidOperationException>(() => subscription.BillNextPeriod());
    }

    [Fact]
    public void It_cannot_start_long_ago_or_during_the_previous_one()
    {
        Plan plan = CreatePlan(BillingInterval.Monthly);

        Assert.Equal(
            BillingErrors.InvalidStart,
            Subscription.Start(Guid.NewGuid(), plan, Today.AddDays(-32), null, Today, Now).Error);
        Assert.Equal(
            BillingErrors.InvalidStart,
            Subscription.Start(Guid.NewGuid(), plan, Today, Today.AddDays(1), Today, Now).Error);
        Assert.True(Subscription.Start(Guid.NewGuid(), plan, Today, Today, Today, Now).IsSuccess);
    }

    [Fact]
    public void A_retired_plan_accepts_nobody()
    {
        Plan plan = CreatePlan(BillingInterval.Monthly);
        plan.Retire(Now);

        Assert.Equal(
            BillingErrors.PlanRetired, Subscription.Start(Guid.NewGuid(), plan, Today, null, Today, Now).Error);
    }

    [Theory]
    [InlineData("basic", 1, 0)]
    [InlineData("", 1, 0)]
    [InlineData("BASIC", -1, 0)]
    [InlineData("BASIC", 1, -1)]
    [InlineData("BASIC", Plan.MaxAmount + 1, 0)]
    public void Invalid_plans_are_refused(string code, long price, long tax) => Assert.Equal(
        BillingErrors.InvalidPlan,
        Plan.Create(code, "Basic", null, BillingInterval.Monthly, price, tax, Now).Error);

    private static Plan CreatePlan(BillingInterval interval) =>
        Plan.Create("BASIC", "Basic", null, interval, 1000, 0, Now).Value;

    private static Result<Subscription> Start(BillingInterval interval) =>
        Subscription.Start(Guid.NewGuid(), CreatePlan(interval), Today, null, Today, Now);
}
