using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChooseWebhookEventsEndpoint(WebhookAdministration administration)
    : Endpoint<ChooseWebhookEventsRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}/webhooks/{webhookId:guid}/events");
        Permissions(MerchantPermissions.WebhooksWrite);
        Summary(summary => summary.Summary = "Choose which events a webhook receives from now on");
    }

    public override async Task HandleAsync(ChooseWebhookEventsRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ChooseEventsAsync(
            req.WebhookId, req.Events!, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct))
            .ToHttpResult());
}
