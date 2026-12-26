using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Application;
using FastEndpoints;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class IssueInvoiceEndpoint(InvoiceAdministration administration) : Endpoint<IssueInvoiceRequest>
{
    public override void Configure()
    {
        Post("admin/billing/invoices/{id:guid}/issue");
        Permissions(PlatformPermissions.BillingWrite);
        Summary(summary =>
        {
            summary.Summary = "Give a draft its number and show it to the merchant";
            summary.Description = "It is an internal record, not a certified tax document.";
        });
    }

    public override async Task HandleAsync(IssueInvoiceRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.IssueAsync(
            req.Id, req.DueOn!.Value, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct))
            .ToHttpResult());
}
