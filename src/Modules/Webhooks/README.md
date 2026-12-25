# Webhooks module

**Owns:** merchant webhook endpoints, signing secrets, outgoing events, delivery attempts, retries and dead letters.

**Does not own:** inbound provider callbacks, which belong to [Providers](../Providers/README.md).

**Rules to protect**

- Delivery is at least once. Each event keeps the same ID across retries.
- Every attempt is recorded.
- A slow or failing merchant endpoint never delays payment processing or other merchants.
- Endpoint URLs cannot target internal networks.

See the [webhook specification](../../../docs/api/webhooks.md).
