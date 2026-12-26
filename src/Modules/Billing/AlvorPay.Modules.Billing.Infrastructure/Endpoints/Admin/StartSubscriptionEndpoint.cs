using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class StartSubscriptionEndpoint(SubscriptionAdministration administration)
    : Endpoint<StartSubscriptionRequest, CreatedBillingResponse>
{
    public override void Configure()
    {
        Post("admin/billing/subscriptions");
        Permissions(PlatformPermissions.BillingWrite);
        Description(builder => builder.Produces<CreatedBillingResponse>(StatusCodes.Status201Created));
        Summary(summary => summary.Summary = "Subscribe a merchant to a plan");
    }

    public override async Task HandleAsync(StartSubscriptionRequest req, CancellationToken ct)
    {
        Result<Subscription> result = await administration.SubscribeAsync(
            req.MerchantId,
            req.PlanId,
            req.StartsOn!.Value,
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Json(
                new CreatedBillingResponse(result.Value.Id), statusCode: StatusCodes.Status201Created)
            : result.Error.ToHttpResult());
    }
}
