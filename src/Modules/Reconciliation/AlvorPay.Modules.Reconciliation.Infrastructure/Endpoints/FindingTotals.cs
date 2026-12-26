using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

internal static class FindingTotals
{
    public static async Task<IReadOnlyList<FindingTotal>> SumAsync(
        this IQueryable<ReconciliationItem> items,
        CancellationToken cancellationToken)
    {
        var rows = await items
            .GroupBy(item => new
            {
                item.Kind,
                item.Finding,
                Currency = item.ExpectedCurrency ?? item.ReportedCurrency,
            })
            .Select(group => new
            {
                group.Key,
                Count = group.Count(),
                Open = group.Count(item => item.ResolvedAt == null),
                Expected = group.Sum(item => item.ExpectedMinorUnits ?? 0),
                Reported = group.Sum(item => item.ReportedMinorUnits ?? 0),
            })
            .ToListAsync(cancellationToken);
        return
        [
            .. rows.OrderBy(row => row.Key.Kind).ThenBy(row => row.Key.Finding).Select(row => new FindingTotal(
                row.Key.Kind.ToText(),
                row.Key.Finding.ToText(),
                row.Key.Currency!,
                row.Count,
                row.Key.Finding == MatchResult.Matched ? 0 : row.Open,
                row.Expected,
                row.Reported)),
        ];
    }
}
