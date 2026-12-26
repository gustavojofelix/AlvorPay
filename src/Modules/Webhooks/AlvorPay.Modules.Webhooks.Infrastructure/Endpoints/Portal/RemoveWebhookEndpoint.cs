using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class RemoveWebhookEndpoint(WebhookAdministration administration) : Endpoint<WebhookRequest>
{
    public override void Configure()
    {
        Delete("portal/merchants/{merchantId:guid}/webhooks/{webhookId:guid}");
        Permissions(MerchantPermissions.WebhooksWrite);
        Summary(summary =>
        {
            summary.Summary = "Stop a webhook";
            summary.Description = "Its history stays. Deliveries that have not succeeded are cancelled.";
        });
    }

    public override async Task HandleAsync(WebhookRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.RemoveAsync(
            req.WebhookId, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct)).ToHttpResult());
}
