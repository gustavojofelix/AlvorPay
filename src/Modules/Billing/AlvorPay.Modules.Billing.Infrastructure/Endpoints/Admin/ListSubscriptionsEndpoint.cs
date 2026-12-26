using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Contracts;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListSubscriptionsEndpoint(BillingDbContext context, IMerchantDirectory merchants)
    : Endpoint<ListSubscriptionsRequest, CursorPage<MerchantSubscription>>
{
    public override void Configure()
    {
        Get("admin/billing/subscriptions");
        Permissions(PlatformPermissions.BillingRead);
        Summary(summary => summary.Summary = "List subscriptions, newest first");
    }

    public override async Task HandleAsync(ListSubscriptionsRequest req, CancellationToken ct)
    {
        IQueryable<Subscription> query = context.Subscriptions.AsNoTracking();
        if (req.MerchantId is { } merchantId)
        {
            query = query.Where(subscription => subscription.MerchantId == merchantId);
        }

        if (req.ActiveOnly)
        {
            query = query.Where(subscription => subscription.CancelledAt == null);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(subscription => subscription.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<Subscription> rows =
            await query.OrderByDescending(subscription => subscription.Id).Take(limit + 1).ToListAsync(ct);
        Guid[] planIds = [.. rows.Select(subscription => subscription.PlanId).Distinct()];
        Dictionary<Guid, Plan> plans = await context.Plans.AsNoTracking()
            .Where(plan => planIds.Contains(plan.Id)).ToDictionaryAsync(plan => plan.Id, ct);
        IReadOnlyDictionary<Guid, MerchantSummary> names =
            await merchants.FindAsync([.. rows.Select(subscription => subscription.MerchantId).Distinct()], ct);
        await Send.OkAsync(
            rows.ToPage(
                limit,
                subscription => new MerchantSubscription(
                    names[subscription.MerchantId],
                    SubscriptionResponse.From(subscription, plans[subscription.PlanId])),
                subscription => subscription.Id),
            ct);
    }
}
