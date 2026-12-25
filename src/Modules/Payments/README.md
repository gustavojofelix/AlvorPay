# Payments module

**Owns:** payments, payment attempts, refunds, state transition history and idempotency of payment and refund requests.

**Depends on:** provider contracts, never a concrete provider.

**Does not own:** settlement status ([Reconciliation](../Reconciliation/README.md)) or merchant notifications ([Webhooks](../Webhooks/README.md)).

**Rules to protect**

- Only confirmed provider evidence moves a payment to `SUCCEEDED`.
- An unknown outcome is not a failure.
- Refunds on a payment never total more than the amount collected, even under concurrent requests.
- Every transition is recorded with its cause and time.

Refunds have their own lifecycle but live here because the refund limit needs the same transaction as the payment. See the [payment lifecycle](../../../docs/architecture/payment-lifecycle.md).
