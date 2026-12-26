using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Portal;

public sealed class GetOwnInvoiceEndpoint(BillingDbContext context) : Endpoint<BillingIdRequest, InvoiceDetails>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/billing/invoices/{id:guid}");
        Permissions(MerchantPermissions.BillingRead);
        Summary(summary => summary.Summary = "Show an issued invoice with its lines");
    }

    public override async Task HandleAsync(BillingIdRequest req, CancellationToken ct)
    {
        Invoice? invoice = await context.Invoices.AsNoTracking().Include(row => row.Lines)
            .SingleOrDefaultAsync(row => row.Id == req.Id && row.Number != null, ct);
        await Send.ResultAsync(invoice is null
            ? BillingErrors.InvoiceNotFound.ToHttpResult()
            : TypedResults.Ok(InvoiceDetails.From(invoice)));
    }
}
