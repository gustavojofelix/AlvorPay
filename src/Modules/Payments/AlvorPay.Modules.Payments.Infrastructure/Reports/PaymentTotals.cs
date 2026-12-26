using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Reports;

/// <summary>Adds up payments in the database. Row-level security limits the raw query to the tenant (ADR-013).</summary>
internal static class PaymentTotals
{
    public static async Task<IReadOnlyList<DailyTotal>> GetDailyTotalsAsync(
        this PaymentsDbContext context,
        DateOnly from,
        DateOnly to,
        Guid? merchantId,
        Guid? applicationId,
        CancellationToken cancellationToken)
    {
        DateTimeOffset start = MozambicanDay.StartOf(from);
        DateTimeOffset end = MozambicanDay.StartOf(to.AddDays(1));

        // The cast fails if a total is too large, which is better than a wrong number.
        return await context.Database.SqlQuery<DailyTotal>(
            $"""
            SELECT (created_at AT TIME ZONE 'UTC' + {MozambicanDay.Offset})::date AS "Day",
                   method AS "Method", status AS "Status",
                   count(*) AS "Count", sum(amount_minor_units)::bigint AS "Amount"
            FROM payments.payments
            WHERE created_at >= {start} AND created_at < {end}
                AND ({merchantId}::uuid IS NULL OR merchant_id = {merchantId}::uuid)
                AND ({applicationId}::uuid IS NULL OR application_id = {applicationId}::uuid)
            GROUP BY 1, 2, 3
            """).ToListAsync(cancellationToken);
    }

    public static Task<long> GetRefundedAsync(
        this PaymentsDbContext context,
        DateOnly from,
        DateOnly to,
        Guid? merchantId,
        Guid? applicationId,
        CancellationToken cancellationToken)
    {
        DateTimeOffset start = MozambicanDay.StartOf(from);
        DateTimeOffset end = MozambicanDay.StartOf(to.AddDays(1));
        return context.Refunds
            .Where(refund => (merchantId == null || refund.MerchantId == merchantId)
                && refund.Status == RefundStatus.Succeeded
                && refund.CreatedAt >= start
                && refund.CreatedAt < end
                && (applicationId == null || refund.ApplicationId == applicationId))
            .SumAsync(refund => refund.AmountMinorUnits, cancellationToken);
    }

    /// <summary>Every status, including those without payments.</summary>
    public static IReadOnlyDictionary<string, long> CountByStatus(this IEnumerable<DailyTotal> rows)
    {
        ILookup<string, DailyTotal> byStatus = rows.ToLookup(row => row.Status);
        return Enum.GetValues<PaymentStatus>().Select(status => status.ToText())
            .ToDictionary(status => status, status => byStatus[status].Sum(row => row.Count));
    }
}
