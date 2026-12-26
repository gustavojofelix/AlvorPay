using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

/// <summary>Reads deliveries, within what the tenant of the request allows.</summary>
internal static class DeliveryQueries
{
    /// <returns>Up to one row more than the page, newest first.</returns>
    public static Task<List<WebhookDelivery>> ListAsync(
        this WebhooksDbContext context,
        ListDeliveriesRequest request,
        CancellationToken cancellationToken)
    {
        IQueryable<WebhookDelivery> query = context.Deliveries.AsNoTracking();
        if (request.MerchantId is { } merchantId)
        {
            query = query.Where(delivery => delivery.MerchantId == merchantId);
        }

        if (request.ApplicationId is { } applicationId)
        {
            query = query.Where(delivery => context.Endpoints.Any(endpoint =>
                endpoint.Id == delivery.EndpointId && endpoint.ApplicationId == applicationId));
        }

        if (request.WebhookId is { } webhookId)
        {
            query = query.Where(delivery => delivery.EndpointId == webhookId);
        }

        if (request.PaymentId is { } paymentId)
        {
            query = query.Where(delivery => delivery.PaymentId == paymentId);
        }

        if (EnumText.Parse<DeliveryStatus>(request.Status) is { } status)
        {
            query = query.Where(delivery => delivery.Status == status);
        }

        if (request.EventType is { } type)
        {
            query = query.Where(delivery => delivery.EventType == type);
        }

        if (request.Cursor is { } cursor)
        {
            query = query.Where(delivery => delivery.Id < cursor);
        }

        return query.OrderByDescending(delivery => delivery.Id).Take(request.GetPageSize() + 1)
            .ToListAsync(cancellationToken);
    }

    public static async Task<(WebhookDelivery Delivery, WebhookDeliveryDetails Details)?> FindDetailsAsync(
        this WebhooksDbContext context,
        Guid deliveryId,
        CancellationToken cancellationToken)
    {
        WebhookDelivery? delivery = await context.Deliveries.AsNoTracking().Include(row => row.Attempts)
            .SingleOrDefaultAsync(row => row.Id == deliveryId, cancellationToken);
        if (delivery is null)
        {
            return null;
        }

        string url = await context.Endpoints.Where(endpoint => endpoint.Id == delivery.EndpointId)
            .Select(endpoint => endpoint.Url).SingleAsync(cancellationToken);
        return (delivery, WebhookDeliveryDetails.From(delivery, url));
    }
}
