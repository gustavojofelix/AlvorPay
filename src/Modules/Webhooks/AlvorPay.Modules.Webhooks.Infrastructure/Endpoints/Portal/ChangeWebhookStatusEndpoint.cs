using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChangeWebhookStatusEndpoint(WebhookAdministration administration)
    : Endpoint<ChangeWebhookStatusRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}/webhooks/{webhookId:guid}/status");
        Permissions(MerchantPermissions.WebhooksWrite);
        Summary(summary =>
        {
            summary.Summary = "Pause or resume a webhook";
            summary.Description = "While it is paused, deliveries wait. They are sent after it is resumed.";
        });
    }

    public override async Task HandleAsync(ChangeWebhookStatusRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.SetPausedAsync(
            req.WebhookId, req.Status == "PAUSED", Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct))
            .ToHttpResult());
}
