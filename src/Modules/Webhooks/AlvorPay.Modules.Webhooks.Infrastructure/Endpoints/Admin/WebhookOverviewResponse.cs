namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Admin;

/// <param name="ActiveWebhooks">Webhooks that have not been removed.</param>
/// <param name="PendingDeliveries">Deliveries that wait for an attempt.</param>
/// <param name="DeadDeliveries">Deliveries that were given up and not sent again.</param>
/// <param name="MostOverdueSeconds">How long the oldest due attempt has waited. Above zero for long means trouble.</param>
public sealed record WebhookOverviewResponse(
    long ActiveWebhooks,
    long PendingDeliveries,
    long DeadDeliveries,
    long MostOverdueSeconds);
