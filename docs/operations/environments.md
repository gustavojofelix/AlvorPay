# Environments and operations

Nothing is deployed. This page sets the requirements that hosting and deployment choices must meet.

## Environments

| Environment | Providers | Data | Users |
|---|---|---|---|
| Local | Mock | Synthetic | Developers |
| Test | Mock | Synthetic, created by CI | Automation |
| Staging | Provider sandboxes | Synthetic | Alvor team |
| Sandbox | Mock, or provider sandboxes | Merchant test data | Merchant developers |
| Production | Live | Real | Merchants |

Production shares no database, credentials or broker with any other environment. Real customer data is never copied out of it.

## Configuration

The web applications have one build for every environment, and [deployment](deployment.md#the-web-applications) lists their two settings.

Settings come from environment variables; secrets come from a secrets manager outside local development. Hosts check required settings at start-up and refuse to run if any is missing. The production host also refuses to start with the mock provider enabled.

[.env.example](../../.env.example) lists the settings, and [deployment](deployment.md) says which host needs which.

Two settings hold database accounts:

| Setting | Account | Given to |
|---|---|---|
| `ConnectionStrings:AlvorPay` | Application | API, worker and admin program |
| `ConnectionStrings:AlvorPayOwner` | Owner of the tables | The deployment step that runs `migrate`, and nothing else |

`migrate` creates the application account if it is missing. That needs an owner who may create roles; otherwise, create the account first. To replace its password, change it in PostgreSQL and then in the setting, because `migrate` never changes it.

## Hosting requirements

- PostgreSQL with point-in-time recovery; any connection pooler must work in session mode ([ADR-013](../decisions/ADR/ADR-013.md))
- RabbitMQ with durable storage
- A public HTTPS endpoint on a port from 11000 to 19000 if M-Pesa callbacks are used; see [provider capabilities](../integrations/provider-capabilities.md)
- Fixed outbound addresses, if a provider requires them
- A location that meets data residency duties, once those are known (OD-R4)

The choice is tracked as OD-T8 in [open decisions](../decisions/open-decisions.md).

## What to monitor

| Signal | Why |
|---|---|
| Payments unresolved past their expected time | Customers may have paid without confirmation |
| Success rate and unknown results by provider | Shows provider faults early |
| Outbox age and dead letters | Shows stalled processing |
| Rejected callbacks | May indicate an attack or a changed specification |
| Dead webhooks (`alvorpay.webhooks.dead`) and the most overdue one | Merchants may be missing updates |
| Unresolved discrepancies | Money and records disagree |

Logs, traces and metrics use OpenTelemetry and share a trace ID from request to webhook. Dashboards and alert limits are set before the pilot.

| A worker that is not ready | A processing loop has stopped |

The metrics for these are `alvorpay.payments.open_reviews`, `alvorpay.payments.most_overdue`, `alvorpay.payments.provider_results`, `alvorpay.outbox.oldest_pending_age`, `alvorpay.consumer.messages`, `alvorpay.webhooks.dead` and `alvorpay.webhooks.most_overdue`. No metric contains personal data. The administration dashboard shows the same figures and the open discrepancies.

To see them locally, start the `monitoring` profile of [compose.yaml](../../deploy/compose.yaml).

## Runbooks

[Runbooks](runbooks.md) and [backup and recovery](backup-and-recovery.md) are written, but nobody has rehearsed them. That must happen before production.
