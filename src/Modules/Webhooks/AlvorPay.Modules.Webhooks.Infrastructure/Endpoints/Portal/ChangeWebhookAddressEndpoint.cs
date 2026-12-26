using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChangeWebhookAddressEndpoint(WebhookAdministration administration)
    : Endpoint<ChangeWebhookAddressRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}/webhooks/{webhookId:guid}/address");
        Permissions(MerchantPermissions.WebhooksWrite);
        Summary(summary =>
        {
            summary.Summary = "Send the webhooks of an application to another address";
            summary.Description = "The secrets stay the same. Deliveries that are waiting go to the new address too.";
        });
    }

    public override async Task HandleAsync(ChangeWebhookAddressRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ChangeAddressAsync(
            req.WebhookId, req.Url!, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct))
            .ToHttpResult());
}
