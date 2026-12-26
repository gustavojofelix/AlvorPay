# Payments module

**Owns:** payments, payment attempts, refunds, checkout sessions, applied provider callbacks, state transition history and idempotency of payment and refund requests.

**Depends on:** provider contracts, never a concrete provider.

**Does not own:** settlement status ([Reconciliation](../Reconciliation/README.md)) or merchant notifications ([Webhooks](../Webhooks/README.md)).

**Rules to protect**

- Only confirmed provider evidence moves a payment to `SUCCEEDED`.
- An unknown outcome is not a failure.
- Refunds on a payment never total more than the amount collected, even under concurrent requests.
- Every transition is recorded with its cause and time.

**Tells other modules:** `PaymentProgressed` for each status on the way, `PaymentFinished` once when a payment reaches its final status, and `RefundStatusChanged`. `IMoneyRecords` gives Reconciliation the payments and refunds of a period.

**Not built yet:** setting a final status by hand with a second approver.

## How it works

`CreatePaymentHandler` saves a payment and its idempotency key. `PaymentProcessor` in the worker then moves each payment forward in three saved steps: begin, call the provider, record the result ([ADR-011](../../../docs/decisions/ADR/ADR-011.md)). Never call a provider from anywhere else, and never inside a transaction.

`RefundProcessor` does the same for refunds. `ReceiveCallbackEndpoint` applies verified messages from providers ([ADR-018](../../../docs/decisions/ADR/ADR-018.md)). [Checkout sessions](../../../docs/api/checkout.md) create ordinary payments.

Alert on `alvorpay.payments.open_reviews` and `alvorpay.payments.most_overdue`.

Refunds have their own lifecycle but live here because the refund limit needs the same transaction as the payment. See the [payment lifecycle](../../../docs/architecture/payment-lifecycle.md).
