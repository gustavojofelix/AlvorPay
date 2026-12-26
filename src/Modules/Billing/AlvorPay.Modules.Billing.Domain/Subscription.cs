using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Billing.Domain;

/// <summary>A merchant's agreement to a plan. Each period leads to one invoice, at its start.</summary>
public sealed class Subscription : IMerchantOwned
{
    private const int MaxDaysInThePast = 31;

    private Subscription(
        Guid id,
        Guid merchantId,
        Guid planId,
        BillingInterval interval,
        DateOnly startsOn,
        DateOnly? nextPeriodStart,
        DateTimeOffset createdAt)
    {
        Id = id;
        MerchantId = merchantId;
        PlanId = planId;
        Interval = interval;
        StartsOn = startsOn;
        NextPeriodStart = nextPeriodStart;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid PlanId { get; }

    public BillingInterval Interval { get; }

    public DateOnly StartsOn { get; }

    /// <summary>How many periods already have an invoice.</summary>
    public int BilledPeriods { get; private set; }

    /// <summary>When the next invoice is due to be written. Null after cancellation.</summary>
    public DateOnly? NextPeriodStart { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? CancelledAt { get; private set; }

    /// <summary>The first day without a subscription, once it is cancelled.</summary>
    public DateOnly? EndsOn { get; private set; }

    /// <param name="merchantId">Who pays.</param>
    /// <param name="plan">What they agreed to.</param>
    /// <param name="startsOn">The first day of the first period.</param>
    /// <param name="earlierEndsOn">When the merchant's previous subscription ends, if there was one.</param>
    /// <param name="today">The current Mozambican day.</param>
    /// <param name="now">The current time.</param>
    public static Result<Subscription> Start(
        Guid merchantId,
        Plan plan,
        DateOnly startsOn,
        DateOnly? earlierEndsOn,
        DateOnly today,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (plan.RetiredAt is not null)
        {
            return Result.Failure<Subscription>(BillingErrors.PlanRetired);
        }

        return startsOn < today.AddDays(-MaxDaysInThePast) || startsOn < earlierEndsOn
            ? Result.Failure<Subscription>(BillingErrors.InvalidStart)
            : Result.Success(new Subscription(
                Guid.CreateVersion7(now), merchantId, plan.Id, plan.Interval, startsOn, startsOn, now));
    }

    /// <summary>Moves on to the next period.</summary>
    /// <returns>The period to bill. The end is the first day of the period after it.</returns>
    public (DateOnly Start, DateOnly End) BillNextPeriod()
    {
        DateOnly start = NextPeriodStart
            ?? throw new InvalidOperationException("A cancelled subscription has no further period.");
        BilledPeriods++;
        NextPeriodStart = GetPeriodStart(BilledPeriods);
        return (start, NextPeriodStart.Value);
    }

    /// <summary>Ends it after the last period that has an invoice.</summary>
    public Result Cancel(DateTimeOffset now)
    {
        if (CancelledAt is not null)
        {
            return Result.Failure(BillingErrors.AlreadyCancelled);
        }

        CancelledAt = now;
        EndsOn = NextPeriodStart;
        NextPeriodStart = null;
        return Result.Success();
    }

    // Always counted from the first day, so that 31 January does not drift to the 28th for good.
    private DateOnly GetPeriodStart(int period) =>
        StartsOn.AddMonths(period * (Interval == BillingInterval.Yearly ? 12 : 1));
}
