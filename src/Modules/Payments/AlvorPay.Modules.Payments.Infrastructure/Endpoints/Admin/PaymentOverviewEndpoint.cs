using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Reports;
using AlvorPay.Modules.Providers.Contracts;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class PaymentOverviewEndpoint(
    PaymentsDbContext context,
    IPaymentProviders providers,
    TimeProvider timeProvider) : EndpointWithoutRequest<PaymentOverviewResponse>
{
    private const int Days = 7;

    public override void Configure()
    {
        Get("admin/dashboard/payments");
        Permissions(PlatformPermissions.DashboardRead);
        Summary(summary => summary.Summary = "Count the payments of the last seven days and what needs attention");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        DateOnly today = MozambicanDay.Of(timeProvider.GetUtcNow());
        DateOnly from = today.AddDays(1 - Days);
        IReadOnlyList<DailyTotal> totals = await context.GetDailyTotalsAsync(
            from, today, merchantId: null, applicationId: null, ct);
        await Send.OkAsync(
            new PaymentOverviewResponse(
                Days,
                totals.CountByStatus(),
                new MoneyResponse(
                    totals.Where(row => row.Status == PaymentStatus.Succeeded.ToText()).Sum(row => row.Amount),
                    Currency.Mzn.Code),
                new MoneyResponse(
                    await context.GetRefundedAsync(from, today, merchantId: null, applicationId: null, ct),
                    Currency.Mzn.Code),
                await context.Reviews.LongCountAsync(review => review.ClosedAt == null, ct),
                await context.Refunds.LongCountAsync(
                    refund => refund.Status == RefundStatus.Pending || refund.Status == RefundStatus.Processing, ct),
                [.. Enum.GetValues<PaymentMethod>().Select(method => Describe(method.ToText(), totals))]),
            ct);
    }

    private MethodRouteResponse Describe(string method, IReadOnlyList<DailyTotal> totals)
    {
        ProviderDescription? provider = providers.FindForMethod(method);
        IReadOnlyDictionary<string, long> counts = totals.Where(row => row.Method == method).CountByStatus();
        return new MethodRouteResponse(
            method,
            provider?.Code,
            provider?.Capabilities.StatusQuery == true,
            counts[PaymentStatus.Succeeded.ToText()],
            counts[PaymentStatus.Failed.ToText()],
            Enum.GetValues<PaymentStatus>().Where(status => !status.IsFinal())
                .Sum(status => counts[status.ToText()]));
    }
}
