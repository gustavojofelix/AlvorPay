using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Admin;

public sealed class GetAnyDeliveryEndpoint(WebhooksDbContext context, IMerchantDirectory merchants)
    : Endpoint<DeliveryRequest, MonitoredDeliveryDetails>
{
    public override void Configure()
    {
        Get("admin/webhook-deliveries/{id:guid}");
        Permissions(PlatformPermissions.WebhooksRead);
        Summary(summary => summary.Summary = "Show a webhook delivery of any merchant with its attempts");
    }

    public override async Task HandleAsync(DeliveryRequest req, CancellationToken ct)
    {
        if (await context.FindDetailsAsync(req.Id, ct) is not { } found)
        {
            await Send.ResultAsync(WebhookErrors.DeliveryNotFound.ToHttpResult());
            return;
        }

        Guid merchantId = found.Delivery.MerchantId;
        await Send.ResultAsync(TypedResults.Ok(new MonitoredDeliveryDetails(
            (await merchants.FindAsync([merchantId], ct))[merchantId], found.Details)));
    }
}
