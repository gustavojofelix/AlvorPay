# Modules

| Module | Owns |
|---|---|
| [Identity](Identity/README.md) | Portal users, roles and permissions |
| [Merchants](Merchants/README.md) | Merchants, applications, API credentials and onboarding |
| [Payments](Payments/README.md) | Payments, refunds and their lifecycles |
| [Providers](Providers/README.md) | Provider adapters, capabilities and callbacks |
| [Webhooks](Webhooks/README.md) | Notifications sent to merchants |
| [Reconciliation](Reconciliation/README.md) | Matching provider records and tracking settlement |
| [Audit](Audit/README.md) | Record of administrative actions |

Merchants, Payments, Providers, Webhooks and Audit have code so far. This split is decided in [ADR-002](../../docs/decisions/ADR/ADR-002.md). [Module boundaries](../../docs/architecture/module-boundaries.md) gives the dependency rules.
