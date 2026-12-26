using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Application;

/// <summary>Drafts one invoice for each period that has begun. A person checks and issues it.</summary>
public sealed class BillingRunHandler(IBillingStore store, TimeProvider timeProvider)
{
    /// <returns>False when no subscription was due.</returns>
    public async Task<bool> BillNextAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        if (await store.LockDueSubscriptionAsync(MozambicanDay.Of(now), cancellationToken) is not { } subscription)
        {
            return false;
        }

        Plan plan = await store.FindPlanAsync(subscription.PlanId, cancellationToken)
            ?? throw new InvalidOperationException($"Plan {subscription.PlanId} no longer exists.");
        (DateOnly start, DateOnly end) = subscription.BillNextPeriod();
        Invoice invoice = Invoice.Draft(
            subscription.MerchantId, subscription.Id, start, end, Invoice.SystemActor, now).Value;
        Result added = invoice.AddLine(plan.Name, 1, plan.PriceMinorUnits, plan.TaxMinorUnits, now);
        if (!added.IsSuccess)
        {
            throw new InvalidOperationException($"Plan {plan.Id} cannot be billed: {added.Error.Code}.");
        }

        store.Add(invoice);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess
            ? true
            : throw new InvalidOperationException(
                $"Subscription {subscription.Id} was not billed: {saved.Error.Code}.");
    }
}
