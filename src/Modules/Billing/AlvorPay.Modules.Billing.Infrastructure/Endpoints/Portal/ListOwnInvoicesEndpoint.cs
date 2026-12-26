using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Portal;

public sealed class ListOwnInvoicesEndpoint(BillingDbContext context)
    : Endpoint<ListOwnInvoicesRequest, CursorPage<InvoiceResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/billing/invoices");
        Permissions(MerchantPermissions.BillingRead);
        Summary(summary => summary.Summary = "List the issued invoices of a merchant, newest first");
    }

    public override async Task HandleAsync(ListOwnInvoicesRequest req, CancellationToken ct)
    {
        // A draft has no number, and neither has one that was cancelled before the merchant saw it.
        IQueryable<Invoice> query = context.Invoices.AsNoTracking().Where(invoice => invoice.Number != null);
        if (req.Cursor is { } cursor)
        {
            query = query.Where(invoice => invoice.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<Invoice> rows = await query.OrderByDescending(invoice => invoice.Id).Take(limit + 1).ToListAsync(ct);
        await Send.OkAsync(rows.ToPage(limit, InvoiceResponse.From, invoice => invoice.Id), ct);
    }
}
