using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class DraftInvoiceEndpoint(InvoiceAdministration administration)
    : Endpoint<DraftInvoiceRequest, CreatedBillingResponse>
{
    public override void Configure()
    {
        Post("admin/billing/invoices");
        Permissions(PlatformPermissions.BillingWrite);
        Description(builder => builder.Produces<CreatedBillingResponse>(StatusCodes.Status201Created));
        Summary(summary => summary.Summary = "Start an invoice by hand. Add its lines next");
    }

    public override async Task HandleAsync(DraftInvoiceRequest req, CancellationToken ct)
    {
        Result<Invoice> result = await administration.DraftAsync(
            req.MerchantId,
            req.PeriodStart!.Value,
            req.PeriodEnd!.Value,
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Json(
                new CreatedBillingResponse(result.Value.Id), statusCode: StatusCodes.Status201Created)
            : result.Error.ToHttpResult());
    }
}
