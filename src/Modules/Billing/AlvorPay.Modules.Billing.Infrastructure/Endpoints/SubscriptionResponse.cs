using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints;

/// <param name="Status"><c>ACTIVE</c> or <c>CANCELLED</c>. A cancelled one still runs until it ends.</param>
/// <param name="NextInvoiceOn">When the next period starts.</param>
/// <param name="EndsOn">The first day without a subscription, once it is cancelled.</param>
public sealed record SubscriptionResponse(
    Guid Id,
    PlanResponse Plan,
    string Status,
    DateOnly StartsOn,
    DateOnly? NextInvoiceOn,
    DateOnly? EndsOn,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CancelledAt)
{
    public static SubscriptionResponse From(Subscription subscription, Plan plan)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        return new SubscriptionResponse(
            subscription.Id,
            PlanResponse.From(plan),
            subscription.CancelledAt is null ? "ACTIVE" : "CANCELLED",
            subscription.StartsOn,
            subscription.NextPeriodStart,
            subscription.EndsOn,
            subscription.CreatedAt,
            subscription.CancelledAt);
    }
}
