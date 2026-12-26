using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using FastEndpoints;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ConfirmInvoicePaymentEndpoint(InvoiceAdministration administration)
    : Endpoint<InvoiceNoteRequest>
{
    public override void Configure()
    {
        Post("admin/billing/invoices/{id:guid}/payment");
        Permissions(PlatformPermissions.BillingWrite);
        Summary(summary => summary.Summary = "Confirm that the money for an invoice arrived, with its reference");
    }

    public override async Task HandleAsync(InvoiceNoteRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.MarkPaidAsync(
            req.Id, req.Note!, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct)).ToHttpResult());
}
