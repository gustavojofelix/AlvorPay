using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class CreatePlanEndpoint(SubscriptionAdministration administration)
    : Endpoint<CreatePlanRequest, PlanResponse>
{
    public override void Configure()
    {
        Post("admin/billing/plans");
        Permissions(PlatformPermissions.BillingWrite);
        Description(builder => builder.Produces<PlanResponse>(StatusCodes.Status201Created));
        Summary(summary =>
        {
            summary.Summary = "Create a plan";
            summary.Description = "Its price never changes. For a new price, create another plan.";
        });
    }

    public override async Task HandleAsync(CreatePlanRequest req, CancellationToken ct)
    {
        Result<Plan> result = await administration.CreatePlanAsync(
            new NewPlan(
                req.Code!,
                req.Name!,
                req.Description,
                EnumText.Parse<BillingInterval>(req.Interval)!.Value,
                req.PriceMinorUnits!.Value,
                req.TaxMinorUnits!.Value),
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Json(PlanResponse.From(result.Value), statusCode: StatusCodes.Status201Created)
            : result.Error.ToHttpResult());
    }
}
