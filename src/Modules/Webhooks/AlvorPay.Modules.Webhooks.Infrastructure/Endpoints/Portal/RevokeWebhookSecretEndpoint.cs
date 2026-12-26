using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class RevokeWebhookSecretEndpoint(WebhookAdministration administration)
    : Endpoint<RevokeWebhookSecretRequest>
{
    public override void Configure()
    {
        Delete("portal/merchants/{merchantId:guid}/webhooks/{webhookId:guid}/secrets/{secretId:guid}");
        Permissions(MerchantPermissions.WebhooksWrite);
        Summary(summary => summary.Summary = "Revoke a signing secret, unless it is the only one");
    }

    public override async Task HandleAsync(RevokeWebhookSecretRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.RevokeSecretAsync(
            req.WebhookId, req.SecretId, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct))
            .ToHttpResult());
}
