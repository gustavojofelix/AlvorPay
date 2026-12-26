using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Reconciliation.Domain;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ReconciliationReportEndpoint(ReconciliationDbContext context)
    : Endpoint<ReconciliationReportRequest, ReconciliationReportResponse>
{
    public override void Configure()
    {
        Get("admin/reports/reconciliation");
        Permissions(PlatformPermissions.ReconciliationRead);
        Summary(summary => summary.Summary = "Sum the comparisons of a period by finding");
    }

    public override async Task HandleAsync(ReconciliationReportRequest req, CancellationToken ct)
    {
        IQueryable<ReconciliationBatch> batches = context.Batches.AsNoTracking().Where(batch =>
            batch.Status == BatchStatus.Completed && batch.Day >= req.From && batch.Day <= req.To
            && (req.Provider == null || batch.ProviderCode == req.Provider));
        List<ReconciliationBatch> rows =
            await batches.OrderBy(batch => batch.Day).ThenBy(batch => batch.ProviderCode).ToListAsync(ct);
        await Send.OkAsync(
            new ReconciliationReportResponse(
                rows.Exists(batch => batch.IsSimulated),
                [.. rows.Select(BatchResponse.From)],
                await context.Items.Where(item => batches.Any(batch => batch.Id == item.BatchId)).SumAsync(ct)),
            ct);
    }
}
