using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Reconciliation.Domain;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class GetBatchEndpoint(ReconciliationDbContext context) : Endpoint<GetBatchRequest, BatchDetails>
{
    public override void Configure()
    {
        Get("admin/reconciliation/batches/{id:guid}");
        Permissions(PlatformPermissions.ReconciliationRead);
        Summary(summary => summary.Summary = "Show a comparison with its totals");
    }

    public override async Task HandleAsync(GetBatchRequest req, CancellationToken ct)
    {
        ReconciliationBatch? batch =
            await context.Batches.AsNoTracking().SingleOrDefaultAsync(row => row.Id == req.Id, ct);
        await Send.ResultAsync(batch is null
            ? ReconciliationErrors.BatchNotFound.ToHttpResult()
            : TypedResults.Ok(new BatchDetails(
                BatchResponse.From(batch),
                await context.Items.Where(item => item.BatchId == batch.Id).SumAsync(ct))));
    }
}
