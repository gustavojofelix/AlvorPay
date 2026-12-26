using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Reconciliation.Domain;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ReconciliationOverviewEndpoint(ReconciliationDbContext context)
    : EndpointWithoutRequest<ReconciliationOverviewResponse>
{
    public override void Configure()
    {
        Get("admin/dashboard/reconciliation");
        Permissions(PlatformPermissions.DashboardRead);
        Summary(summary => summary.Summary = "Count what reconciliation found and nobody has explained");
    }

    public override async Task HandleAsync(CancellationToken ct) => await Send.OkAsync(
        new ReconciliationOverviewResponse(
            await context.OpenItems.LongCountAsync(ct),
            await context.Batches.LongCountAsync(
                failed => failed.Status == BatchStatus.Failed && !context.Batches.Any(
                    later => later.ProviderCode == failed.ProviderCode && later.Day == failed.Day
                        && later.Status == BatchStatus.Completed),
                ct),
            await context.Batches.Where(batch => batch.Status == BatchStatus.Completed)
                .MaxAsync(batch => batch.FinishedAt, ct)),
        ct);
}
