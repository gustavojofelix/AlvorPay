using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class BillingOverviewEndpoint(BillingDbContext context, TimeProvider timeProvider)
    : EndpointWithoutRequest<BillingOverviewResponse>
{
    public override void Configure()
    {
        Get("admin/dashboard/billing");
        Permissions(PlatformPermissions.BillingRead);
        Summary(summary => summary.Summary = "Count subscriptions and the invoices that need attention");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        DateOnly today = MozambicanDay.Of(timeProvider.GetUtcNow());
        IQueryable<Invoice> unpaid = context.Invoices.Where(
            invoice => invoice.Status == InvoiceStatus.Issued && invoice.CurrencyCode == Currency.Mzn.Code);
        await Send.OkAsync(
            new BillingOverviewResponse(
                await context.Subscriptions.LongCountAsync(row => row.CancelledAt == null, ct),
                await context.Invoices.LongCountAsync(invoice => invoice.Status == InvoiceStatus.Draft, ct),
                await unpaid.LongCountAsync(ct),
                await unpaid.LongCountAsync(invoice => invoice.DueOn < today, ct),
                await unpaid.SumAsync(invoice => invoice.NetMinorUnits + invoice.TaxMinorUnits, ct),
                Currency.Mzn.Code),
            ct);
    }
}
