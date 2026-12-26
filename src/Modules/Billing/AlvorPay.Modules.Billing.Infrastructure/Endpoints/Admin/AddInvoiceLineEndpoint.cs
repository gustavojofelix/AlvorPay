using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using FastEndpoints;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class AddInvoiceLineEndpoint(InvoiceAdministration administration) : Endpoint<AddInvoiceLineRequest>
{
    public override void Configure()
    {
        Post("admin/billing/invoices/{id:guid}/lines");
        Permissions(PlatformPermissions.BillingWrite);
        Summary(summary => summary.Summary = "Add a line to a draft");
    }

    public override async Task HandleAsync(AddInvoiceLineRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.AddLineAsync(
            req.Id,
            req.Description!,
            req.Quantity,
            req.UnitPriceMinorUnits!.Value,
            req.TaxMinorUnits!.Value,
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct)).ToHttpResult());
}
