using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class RetirePlanEndpoint(SubscriptionAdministration administration) : Endpoint<BillingIdRequest>
{
    public override void Configure()
    {
        Post("admin/billing/plans/{id:guid}/retirement");
        Permissions(PlatformPermissions.BillingWrite);
        Description(
            builder => builder.Accepts<BillingIdRequest>().Produces(StatusCodes.Status204NoContent),
            clearDefaults: true);
        Summary(summary => summary.Summary = "Close a plan for new subscriptions. Existing ones continue");
    }

    public override async Task HandleAsync(BillingIdRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.RetirePlanAsync(
            req.Id, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct)).ToHttpResult());
}
