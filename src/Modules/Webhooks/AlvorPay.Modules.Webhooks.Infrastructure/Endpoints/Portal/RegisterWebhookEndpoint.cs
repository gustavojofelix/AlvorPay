using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class RegisterWebhookEndpoint(WebhookAdministration administration)
    : Endpoint<RegisterWebhookRequest, NewSecret>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/webhooks");
        Permissions(MerchantPermissions.WebhooksWrite);
        Description(builder => builder.Produces<NewSecret>(StatusCodes.Status201Created), clearDefaults: false);
        Summary(summary =>
        {
            summary.Summary = "Register the webhook of an application";
            summary.Description = "The answer contains the signing secret. It is never shown again.";
        });
    }

    public override async Task HandleAsync(RegisterWebhookRequest req, CancellationToken ct)
    {
        Result<NewSecret> result = await administration.RegisterAsync(
            req.ApplicationId,
            req.Url!,
            req.Events,
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Json(result.Value, statusCode: StatusCodes.Status201Created)
            : result.Error.ToHttpResult());
    }
}
