using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class GetMerchantDeliveryEndpoint(WebhooksDbContext context)
    : Endpoint<DeliveryRequest, WebhookDeliveryDetails>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/webhook-deliveries/{id:guid}");
        Permissions(MerchantPermissions.WebhooksRead);
        Summary(summary => summary.Summary = "Show what was sent and what the application answered");
    }

    public override async Task HandleAsync(DeliveryRequest req, CancellationToken ct) =>
        await Send.ResultAsync(await context.FindDetailsAsync(req.Id, ct) is { } found
            ? TypedResults.Ok(found.Details)
            : WebhookErrors.DeliveryNotFound.ToHttpResult());
}
