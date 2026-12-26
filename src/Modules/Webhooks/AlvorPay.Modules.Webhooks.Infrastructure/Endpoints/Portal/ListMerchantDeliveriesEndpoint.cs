using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ListMerchantDeliveriesEndpoint(WebhooksDbContext context)
    : Endpoint<ListDeliveriesRequest, CursorPage<WebhookDeliveryResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/webhook-deliveries");
        Permissions(MerchantPermissions.WebhooksRead);
        Summary(summary => summary.Summary = "List the webhook deliveries of a merchant, newest first");
    }

    public override async Task HandleAsync(ListDeliveriesRequest req, CancellationToken ct)
    {
        List<WebhookDelivery> rows = await context.ListAsync(req, ct);
        await Send.OkAsync(
            rows.ToPage(req.GetPageSize(), WebhookDeliveryResponse.From, delivery => delivery.Id), ct);
    }
}
