using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Reports;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class PaymentReportEndpoint(PaymentsDbContext context)
    : Endpoint<PaymentReportRequest, PaymentReportResponse>
{
    // The only currency so far. A second one needs separate totals, because amounts cannot be added up.
    private static readonly string CurrencyCode = Currency.Mzn.Code;

    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/reports/payments");
        Permissions(MerchantPermissions.ReportsRead);
        Summary(summary =>
        {
            summary.Summary = "Summarise the payments of a merchant over some days";
            summary.Description =
                "Payments count on the day they were created, in Mozambican time. Collected means SUCCEEDED, "
                + "before refunds. It does not mean that the money was settled.";
        });
    }

    public override async Task HandleAsync(PaymentReportRequest req, CancellationToken ct)
    {
        int days = req.To.DayNumber - req.From.DayNumber + 1;
        DateOnly previousFrom = req.From.AddDays(-days);
        IReadOnlyList<DailyTotal> all =
            await context.GetDailyTotalsAsync(previousFrom, req.To, req.MerchantId, req.ApplicationId, ct);
        DailyTotal[] current = [.. all.Where(row => row.Day >= req.From)];
        DailyTotal[] succeeded = [.. current.Where(row => row.Status == PaymentStatus.Succeeded.ToText())];
        await Send.OkAsync(
            new PaymentReportResponse(
                req.MerchantId,
                new DayRange(req.From, req.To),
                Add(succeeded),
                Add(all.Where(row => row.Day < req.From && row.Status == PaymentStatus.Succeeded.ToText())),
                new MoneyResponse(
                    await context.GetRefundedAsync(req.From, req.To, req.MerchantId, req.ApplicationId, ct),
                    CurrencyCode),
                current.CountByStatus(),
                [
                    .. Enumerable.Range(0, days).Select(req.From.AddDays).Select(day =>
                        new DailyVolume(
                            day,
                            Add(succeeded.Where(row => row.Day == day)),
                            succeeded.Where(row => row.Day == day).Sum(row => row.Count))),
                ],
                [
                    .. succeeded.GroupBy(row => row.Method).OrderBy(group => group.Key, StringComparer.Ordinal)
                        .Select(group => new MethodVolume(group.Key, Add(group), group.Sum(row => row.Count))),
                ]),
            ct);
    }

    private static MoneyResponse Add(IEnumerable<DailyTotal> rows) =>
        new(rows.Sum(row => row.Amount), CurrencyCode);
}
