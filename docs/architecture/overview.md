# Architecture overview

AlvorPay is a modular monolith: one codebase and one PostgreSQL database, divided into modules with enforced boundaries. [ADR-001](../decisions/ADR/ADR-001.md) records why.

## System context

```mermaid
flowchart LR
    App[Merchant application] -->|REST API| AP[AlvorPay]
    Staff[Merchant and Alvor staff] --> Portal[Angular portal] --> AP
    Customer[Customer] --> Checkout[Checkout page] --> AP
    AP -->|Signed webhooks| App
    AP <-->|Requests and callbacks| MP[M-Pesa]
    AP <-->|Requests and callbacks| EM[e-Mola]
    AP <-->|Hosted checkout| CA[Card acquirer]
```

The provider links show intent. Actual interaction depends on each provider's confirmed specification, listed in [provider capabilities](../integrations/provider-capabilities.md).

## How a payment moves through the system

1. The API authenticates the application, validates the request and checks the idempotency key.
2. Payments stores the payment, its first transitions and the idempotency key in one transaction. The API returns `PENDING`.
3. The worker claims the payment, saves a payment attempt, then asks Providers to submit it. [ADR-011](../decisions/ADR/ADR-011.md) explains why no message is involved.
4. The adapter calls the provider and returns a normalised result. An unclear outcome is reported as unknown.
5. A provider response, verified callback or status query supplies evidence of the final outcome.
6. Payments applies the transition. When the payment finishes, it also writes an event to the outbox.
7. Webhooks notifies the merchant. Reconciliation compares the payment with the provider's statement on the next day.

Refunds follow the same steps.

## Principles that shape the design

- **Provider independence.** Payments knows contracts and capabilities, never provider names or models. [ADR-003](../decisions/ADR/ADR-003.md)
- **Unknown is a real outcome.** A timeout does not reveal whether money moved. The system investigates instead of guessing.
- **At-least-once everywhere.** Messages, callbacks and webhooks can arrive twice or out of order, so handlers tolerate both. [ADR-006](../decisions/ADR/ADR-006.md)
- **Traceable money.** Every financial state change has a recorded cause, and nothing financial is deleted.
- **Isolated tenants.** Every merchant-owned record is scoped and every query enforces it.

## Quality priorities

When goals conflict, this order from CLAUDE.md applies: financial correctness, security, architectural consistency, maintainability, testability, developer experience, performance.

## Further detail

[Module boundaries](module-boundaries.md) · [Payment lifecycle](payment-lifecycle.md) · [Messaging and idempotency](messaging-and-idempotency.md) · [Security](security.md) · [Testing strategy](testing-strategy.md)
