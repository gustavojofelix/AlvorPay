using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Portal;

public sealed class GetOwnSubscriptionEndpoint(BillingDbContext context)
    : EndpointWithoutRequest<SubscriptionResponse>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/billing/subscription");
        Permissions(MerchantPermissions.BillingRead);
        Summary(summary => summary.Summary = "Show the latest subscription of a merchant");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Subscription? subscription = await context.Subscriptions.AsNoTracking()
            .OrderByDescending(row => row.Id).FirstOrDefaultAsync(ct);
        await Send.ResultAsync(subscription is null
            ? BillingErrors.SubscriptionNotFound.ToHttpResult()
            : TypedResults.Ok(SubscriptionResponse.From(
                subscription,
                await context.Plans.AsNoTracking().SingleAsync(plan => plan.Id == subscription.PlanId, ct))));
    }
}
