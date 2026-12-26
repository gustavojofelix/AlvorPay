using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Contracts;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListInvoicesEndpoint(BillingDbContext context, IMerchantDirectory merchants)
    : Endpoint<ListInvoicesRequest, CursorPage<MerchantInvoice>>
{
    public override void Configure()
    {
        Get("admin/billing/invoices");
        Permissions(PlatformPermissions.BillingRead);
        Summary(summary => summary.Summary = "List invoices of all merchants, newest first");
    }

    public override async Task HandleAsync(ListInvoicesRequest req, CancellationToken ct)
    {
        IQueryable<Invoice> query = context.Invoices.AsNoTracking();
        if (req.MerchantId is { } merchantId)
        {
            query = query.Where(invoice => invoice.MerchantId == merchantId);
        }

        if (EnumText.Parse<InvoiceStatus>(req.Status) is { } status)
        {
            query = query.Where(invoice => invoice.Status == status);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(invoice => invoice.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<Invoice> rows = await query.OrderByDescending(invoice => invoice.Id).Take(limit + 1).ToListAsync(ct);
        IReadOnlyDictionary<Guid, MerchantSummary> names =
            await merchants.FindAsync([.. rows.Select(invoice => invoice.MerchantId).Distinct()], ct);
        await Send.OkAsync(
            rows.ToPage(
                limit,
                invoice => new MerchantInvoice(names[invoice.MerchantId], InvoiceResponse.From(invoice)),
                invoice => invoice.Id),
            ct);
    }
}
