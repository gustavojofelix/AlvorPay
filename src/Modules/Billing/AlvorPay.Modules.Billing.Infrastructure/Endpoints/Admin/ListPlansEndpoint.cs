using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListPlansEndpoint(BillingDbContext context) : EndpointWithoutRequest<IReadOnlyList<PlanResponse>>
{
    public override void Configure()
    {
        Get("admin/billing/plans");
        Permissions(PlatformPermissions.BillingRead);
        Summary(summary => summary.Summary = "List every plan, retired ones included");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        List<Plan> plans = await context.Plans.AsNoTracking().OrderBy(plan => plan.Code).ToListAsync(ct);
        await Send.OkAsync([.. plans.Select(PlanResponse.From)], ct);
    }
}
