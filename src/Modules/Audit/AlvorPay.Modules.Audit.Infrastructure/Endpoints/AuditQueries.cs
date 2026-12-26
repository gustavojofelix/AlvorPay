using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

internal static class AuditQueries
{
    /// <returns>Up to one row more than the page, newest first.</returns>
    public static Task<List<AuditEntry>> ListAsync(
        this AuditDbContext context,
        ListAuditEntriesRequest request,
        CancellationToken cancellationToken)
    {
        IQueryable<AuditEntry> query = context.Entries.AsNoTracking();
        if (request.MerchantId is { } merchantId)
        {
            query = query.Where(entry => entry.MerchantId == merchantId);
        }

        if (request.Action is { } action)
        {
            query = query.Where(entry => entry.Action == action);
        }

        if (request.Actor is { } actor)
        {
            query = query.Where(entry => entry.Actor == actor);
        }

        if (request.ResourceType is { } type)
        {
            query = query.Where(entry => entry.ResourceType == type);
        }

        if (request.ResourceId is { } resourceId)
        {
            query = query.Where(entry => entry.ResourceId == resourceId);
        }

        if (request.From is { } from)
        {
            query = query.Where(entry => entry.OccurredAt >= from.ToUniversalTime());
        }

        if (request.To is { } to)
        {
            query = query.Where(entry => entry.OccurredAt < to.ToUniversalTime());
        }

        if (request.Cursor is { } cursor)
        {
            query = query.Where(entry => entry.Id < cursor);
        }

        // Their IDs begin with the time of the action.
        return query.OrderByDescending(entry => entry.Id).Take(request.GetPageSize() + 1)
            .ToListAsync(cancellationToken);
    }
}
