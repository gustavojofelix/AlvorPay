# Modules

| Module | Owns |
|---|---|
| [Identity](Identity/README.md) | Portal users, roles and permissions |
| [Merchants](Merchants/README.md) | Merchants, applications, API credentials and onboarding |
| [Payments](Payments/README.md) | Payments, refunds and their lifecycles |
| [Providers](Providers/README.md) | Provider adapters, capabilities and callbacks |
| [Webhooks](Webhooks/README.md) | Notifications sent to merchants |
| [Reconciliation](Reconciliation/README.md) | Comparing payments with provider statements |
| [Billing](Billing/README.md) | What merchants pay Alvor: plans, subscriptions and invoices |
| [Audit](Audit/README.md) | Record of administrative actions |

[ADR-002](../../docs/decisions/ADR/ADR-002.md) decides this split, and [ADR-017](../../docs/decisions/ADR/ADR-017.md) adds Billing. [Module boundaries](../../docs/architecture/module-boundaries.md) gives the dependency rules.
