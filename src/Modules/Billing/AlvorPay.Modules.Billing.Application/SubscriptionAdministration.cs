using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Billing.Application;

/// <summary>Manages plans and who uses them. Every change is audited.</summary>
public sealed class SubscriptionAdministration(
    IBillingStore store,
    IMerchantDirectory merchants,
    TimeProvider timeProvider)
{
    public async Task<Result<Plan>> CreatePlanAsync(NewPlan plan, Actor actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        DateTimeOffset now = timeProvider.GetUtcNow();
        Result<Plan> created = Plan.Create(
            plan.Code, plan.Name, plan.Description, plan.Interval, plan.PriceMinorUnits, plan.TaxMinorUnits, now);
        if (!created.IsSuccess)
        {
            return created;
        }

        store.Add(created.Value);
        store.Outbox.Record(actor, "plan.created", "plan", created.Value.Id, merchantId: null, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? created : Result.Failure<Plan>(saved.Error);
    }

    public async Task<Result> RetirePlanAsync(Guid planId, Actor actor, CancellationToken cancellationToken)
    {
        if (await store.FindPlanAsync(planId, cancellationToken) is not { } plan)
        {
            return Result.Failure(BillingErrors.PlanNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (!plan.Retire(now))
        {
            return Result.Success();
        }

        store.Outbox.Record(actor, "plan.retired", "plan", plan.Id, merchantId: null, now);
        return await store.SaveAsync(cancellationToken);
    }

    public async Task<Result<Subscription>> SubscribeAsync(
        Guid merchantId,
        Guid planId,
        DateOnly startsOn,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (!(await merchants.FindAsync([merchantId], cancellationToken)).ContainsKey(merchantId))
        {
            return Result.Failure<Subscription>(BillingErrors.MerchantNotFound);
        }

        if (await store.FindPlanAsync(planId, cancellationToken) is not { } plan)
        {
            return Result.Failure<Subscription>(BillingErrors.PlanNotFound);
        }

        Subscription? earlier = await store.FindLatestSubscriptionAsync(merchantId, cancellationToken);
        if (earlier is { CancelledAt: null })
        {
            return Result.Failure<Subscription>(BillingErrors.AlreadySubscribed);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result<Subscription> started =
            Subscription.Start(merchantId, plan, startsOn, earlier?.EndsOn, MozambicanDay.Of(now), now);
        if (!started.IsSuccess)
        {
            return started;
        }

        store.Add(started.Value);
        store.Outbox.Record(
            actor, "subscription.started", "subscription", started.Value.Id, merchantId, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? started : Result.Failure<Subscription>(saved.Error);
    }

    public async Task<Result> CancelAsync(Guid subscriptionId, Actor actor, CancellationToken cancellationToken)
    {
        if (await store.FindSubscriptionAsync(subscriptionId, cancellationToken) is not { } subscription)
        {
            return Result.Failure(BillingErrors.SubscriptionNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result cancelled = subscription.Cancel(now);
        if (!cancelled.IsSuccess)
        {
            return cancelled;
        }

        store.Outbox.Record(
            actor, "subscription.cancelled", "subscription", subscription.Id, subscription.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }
}
