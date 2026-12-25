# Webhooks module

**Owns:** merchant webhook endpoints, signing secrets, outgoing events, delivery attempts, retries and dead letters.

**Does not own:** inbound provider callbacks, which belong to [Providers](../Providers/README.md).

**Rules to protect**

- Delivery is at least once. Each event keeps the same ID across retries.
- Every attempt is recorded.
- A slow or failing merchant endpoint never delays payment processing or other merchants.
- Endpoint URLs cannot target internal networks.

## How it works

`QueuePaymentWebhook` turns a payment event into a delivery. `WebhookProcessor` in the worker then moves each delivery forward in three steps: save the attempt, send it, save the result. `WebhookHttpHandler` checks addresses when it connects, so never send a webhook with any other HTTP client.

Alert on `alvorpay.webhooks.dead` and `alvorpay.webhooks.most_overdue`.

[ADR-012](../../../docs/decisions/ADR/ADR-012.md) records the design. Merchants read the [webhook specification](../../../docs/api/webhooks.md).
