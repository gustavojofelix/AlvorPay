# Database schema

One schema for each module ([ADR-004](../decisions/ADR/ADR-004.md)). The migrations are authoritative; this page helps you find your way.

| Schema | Tables |
|---|---|
| `identity` | `users`, `memberships`, `user_sessions`, `email_links`, `recovery_codes` |
| `merchants` | `merchants`, `applications`, `api_credentials` |
| `payments` | `payments`, `payment_attempts`, `payment_transitions`, `payment_reviews`, `refunds`, `refund_transitions`, `checkout_sessions`, `provider_callbacks`, `idempotency_records` |
| `providers` | `provider_settings`, `provider_health` |
| `webhooks` | `webhook_endpoints`, `webhook_secrets`, `webhook_deliveries`, `webhook_attempts` |
| `reconciliation` | `reconciliation_batches`, `reconciliation_items`, `statement_entries` |
| `billing` | `plans`, `subscriptions`, `invoices`, `invoice_lines`, `invoice_events`, `invoice_counters` |
| `audit` | `audit_entries` |

A module that sends events also has an outbox table, and one that receives them an inbox table.

## The money

```mermaid
erDiagram
    merchants ||--o{ applications : has
    applications ||--o{ api_credentials : has
    applications ||..o{ payments : creates
    checkout_sessions |o--o{ payments : "leads to"
    payments ||--o{ payment_attempts : has
    payments ||--o{ payment_transitions : has
    payments ||--o{ payment_reviews : has
    payments ||--o{ refunds : has
    refunds ||--o{ refund_transitions : has
    payments ||..o{ webhook_deliveries : announces
    reconciliation_batches ||--o{ statement_entries : imports
    reconciliation_batches ||--o{ reconciliation_items : finds
    payments ||..o{ reconciliation_items : "is compared in"
    merchants ||..o{ subscriptions : has
    subscriptions |o--o{ invoices : causes
    invoices ||--o{ invoice_lines : has
    invoices ||--o{ invoice_events : has
```

A dotted line crosses modules. It is an ID without a foreign key.

## What the database itself refuses

- Rows of another merchant, through row-level security on every table with `merchant_id`
- Changing or deleting transitions, statement entries, invoice events and audit entries
- Deleting payments, refunds, reconciliation results, plans, subscriptions and invoices
- Any change of a table by the application's account

[Database standards](database-standards.md) gives the rules for new tables.
