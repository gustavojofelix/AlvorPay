using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ListItemsEndpoint(ReconciliationDbContext context)
    : Endpoint<ListItemsRequest, CursorPage<ItemResponse>>
{
    public override void Configure()
    {
        Get("admin/reconciliation/items");
        Permissions(PlatformPermissions.ReconciliationRead);
        Summary(summary => summary.Summary = "List compared payments and refunds, newest first");
    }

    public override async Task HandleAsync(ListItemsRequest req, CancellationToken ct)
    {
        IQueryable<ReconciliationItem> query = (req.OpenOnly ? context.OpenItems : context.Items).AsNoTracking();
        if (req.BatchId is { } batchId)
        {
            query = query.Where(item => item.BatchId == batchId);
        }

        if (EnumText.Parse<MatchResult>(req.Finding) is { } finding)
        {
            query = query.Where(item => item.Finding == finding);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(item => item.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<ReconciliationItem> rows =
            await query.OrderByDescending(item => item.Id).Take(limit + 1).ToListAsync(ct);
        await Send.OkAsync(rows.ToPage(limit, ItemResponse.From, item => item.Id), ct);
    }
}
