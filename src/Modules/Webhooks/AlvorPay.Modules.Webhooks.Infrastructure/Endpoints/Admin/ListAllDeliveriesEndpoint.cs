using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Admin;

public sealed class ListAllDeliveriesEndpoint(WebhooksDbContext context, IMerchantDirectory merchants)
    : Endpoint<ListDeliveriesRequest, CursorPage<MonitoredDelivery>>
{
    public override void Configure()
    {
        Get("admin/webhook-deliveries");
        Permissions(PlatformPermissions.WebhooksRead);
        Summary(summary => summary.Summary = "List webhook deliveries across merchants, newest first");
    }

    public override async Task HandleAsync(ListDeliveriesRequest req, CancellationToken ct)
    {
        List<WebhookDelivery> rows = await context.ListAsync(req, ct);
        IReadOnlyDictionary<Guid, MerchantSummary> names =
            await merchants.FindAsync([.. rows.Select(delivery => delivery.MerchantId).Distinct()], ct);
        await Send.OkAsync(
            rows.ToPage(
                req.GetPageSize(),
                delivery => new MonitoredDelivery(
                    names[delivery.MerchantId], WebhookDeliveryResponse.From(delivery)),
                delivery => delivery.Id),
            ct);
    }
}
