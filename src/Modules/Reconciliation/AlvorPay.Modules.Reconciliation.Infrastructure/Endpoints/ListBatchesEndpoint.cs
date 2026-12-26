using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ListBatchesEndpoint(ReconciliationDbContext context)
    : Endpoint<ListBatchesRequest, CursorPage<BatchResponse>>
{
    public override void Configure()
    {
        Get("admin/reconciliation/batches");
        Permissions(PlatformPermissions.ReconciliationRead);
        Summary(summary => summary.Summary = "List comparisons with provider statements, newest first");
    }

    public override async Task HandleAsync(ListBatchesRequest req, CancellationToken ct)
    {
        IQueryable<ReconciliationBatch> query = context.Batches.AsNoTracking();
        if (req.Provider is { } provider)
        {
            query = query.Where(batch => batch.ProviderCode == provider);
        }

        if (EnumText.Parse<BatchStatus>(req.Status) is { } status)
        {
            query = query.Where(batch => batch.Status == status);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(batch => batch.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<ReconciliationBatch> rows =
            await query.OrderByDescending(batch => batch.Id).Take(limit + 1).ToListAsync(ct);
        await Send.OkAsync(rows.ToPage(limit, BatchResponse.From, batch => batch.Id), ct);
    }
}
