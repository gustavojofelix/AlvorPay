using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class AddWebhookSecretEndpoint(WebhookAdministration administration)
    : Endpoint<WebhookRequest, NewSecret>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/webhooks/{webhookId:guid}/secrets");
        Permissions(MerchantPermissions.WebhooksWrite);
        Description(
            builder => builder.Accepts<WebhookRequest>().Produces<NewSecret>(StatusCodes.Status201Created),
            clearDefaults: true);
        Summary(summary =>
        {
            summary.Summary = "Add a second signing secret, to replace the first";
            summary.Description =
                "Both sign every webhook until one is revoked. The new secret is never shown again.";
        });
    }

    public override async Task HandleAsync(WebhookRequest req, CancellationToken ct)
    {
        Result<NewSecret> result = await administration.RotateSecretAsync(
            req.WebhookId, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Json(result.Value, statusCode: StatusCodes.Status201Created)
            : result.Error.ToHttpResult());
    }
}
