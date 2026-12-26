using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Contracts;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class GetInvoiceEndpoint(BillingDbContext context, IMerchantDirectory merchants)
    : Endpoint<BillingIdRequest, MerchantInvoiceDetails>
{
    public override void Configure()
    {
        Get("admin/billing/invoices/{id:guid}");
        Permissions(PlatformPermissions.BillingRead);
        Summary(summary => summary.Summary = "Show an invoice with its lines and history");
    }

    public override async Task HandleAsync(BillingIdRequest req, CancellationToken ct)
    {
        Invoice? invoice = await context.Invoices.AsNoTracking().AsSplitQuery()
            .Include(row => row.Lines).Include(row => row.Events)
            .SingleOrDefaultAsync(row => row.Id == req.Id, ct);
        if (invoice is null)
        {
            await Send.ResultAsync(BillingErrors.InvoiceNotFound.ToHttpResult());
            return;
        }

        await Send.ResultAsync(TypedResults.Ok(new MerchantInvoiceDetails(
            (await merchants.FindAsync([invoice.MerchantId], ct))[invoice.MerchantId],
            InvoiceDetails.From(invoice),
            [
                .. invoice.Events.OrderBy(change => change.OccurredAt).Select(change => new InvoiceEventResponse(
                    change.ToStatus.ToText(), change.Note, change.Actor, change.OccurredAt)),
            ])));
    }
}
