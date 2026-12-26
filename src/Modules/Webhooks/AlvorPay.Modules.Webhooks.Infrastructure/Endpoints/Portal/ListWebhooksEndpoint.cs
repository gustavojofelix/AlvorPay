using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ListWebhooksEndpoint(WebhooksDbContext context)
    : EndpointWithoutRequest<IReadOnlyList<WebhookResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/webhooks");
        Permissions(MerchantPermissions.WebhooksRead);
        Summary(summary => summary.Summary = "List the active webhooks of a merchant, one for each application");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        List<WebhookEndpoint> endpoints = await context.Endpoints.AsNoTracking()
            .Include(endpoint => endpoint.Secrets)
            .Where(endpoint => endpoint.RemovedAt == null)
            .OrderBy(endpoint => endpoint.Id)
            .ToListAsync(ct);
        await Send.OkAsync([.. endpoints.Select(WebhookResponse.From)], ct);
    }
}
