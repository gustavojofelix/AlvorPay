# How the portals use the API

Every page gets its data from the AlvorPay API through a gateway. This page maps the gateways to the endpoints, and lists what the API does not offer.

Paths are under `/api/v1`. `{m}` stands for `portal/merchants/{merchantId}`. The exact contract is [openapi.json](../api/openapi.json).

## Keeping both sides in step

The API is the source of truth. Its TypeScript types are generated, never written by hand:

1. Change the API, then write its contract to `docs/api/openapi.json`:

   ```shell
   UPDATE_OPENAPI=true dotnet test --project tests/AlvorPay.HostTests
   ```

2. Generate the types, in `src/frontend/alvorpay`:

   ```shell
   npm run api:generate
   ```

3. Build. A field that was renamed or removed is now a type error in the HTTP class that uses it.

`OpenApiTests` fails when the file differs from the API, and CI fails when the types differ from the file.

## Gateways and endpoints

| Gateway | Used by | Endpoints |
|---|---|---|
| `AuthenticationGateway` | All portals | `auth/session`, `sign-in`, `second-factor`, `second-factor/setup`, `sign-out`, `password-reset-requests`, `password-resets`, `invitations/accept`, `email-verification-requests`, `email-verifications`, `password`, `profile`; `GET portal/merchants` |
| `PaymentsGateway` | Merchant | `{m}/payments`, with `/{id}`, `/{id}/events`, `/{id}/cancellation` and `/{id}/refunds`; `{m}/refunds` |
| `PaymentReportsGateway` | Merchant | `GET {m}/reports/payments` |
| `ApplicationsGateway` | Merchant, developer | `{m}/applications`, with `/{id}` and `/{id}/status` |
| `BusinessGateway` | Merchant | `GET`, `PUT {m}`; `POST {m}/verification-requests` |
| `TeamGateway` | Merchant | `{m}/members`, with `/{id}` |
| `MerchantBillingGateway` | Merchant | `{m}/billing/subscription`, `{m}/billing/invoices` |
| `ApiKeysGateway` | Merchant, developer | `{m}/applications/{id}/keys`, with `/{keyId}` and `/{keyId}/rotate` |
| `WebhooksGateway` | Merchant, developer | `{m}/webhooks`, with `/{id}/address`, `/events`, `/status` and `/secrets`; `{m}/webhook-deliveries`, with `/{id}/retry` |
| `SandboxGateway` | Developer | `POST {m}/test-payments`; `GET {m}/payments` |
| `CheckoutGateway` | Checkout | `GET checkout/sessions/{id}`; `POST checkout/sessions/{id}/payments` |
| `DashboardGateway` | Admin | `admin/dashboard/payments`, `/merchants`, `/webhooks`, `/reconciliation` and `/billing` |
| `MerchantAdministrationGateway` | Admin | `admin/merchants`, with `/{id}`, `/status`, `/limits`, `/verification`, `/payment-methods/{method}`, `/owners`, `/members` and `/applications`; `admin/applications`, with `/{id}/status` |
| `MonitoringGateway` | Admin | `admin/payments`, with `/{id}`; `admin/reviews`, with `/{id}/closing` |
| `DeliveriesGateway` | Admin | `admin/webhook-deliveries`, with `/{id}` and `/{id}/retry` |
| `ProvidersGateway` | Admin | `admin/providers`, with `/{code}/availability` |
| `ReconciliationGateway` | Admin | `admin/reconciliation/batches` and `/items`; `admin/reports/reconciliation` |
| `BillingGateway` | Admin | `admin/billing/plans`, `/subscriptions` and `/invoices` |
| `UsersGateway` | Admin | `admin/users`, `admin/roles` |
| `AuditGateway` | Admin | `admin/audit-entries` |

Every application also reads `GET environment` once. It says whether payments are simulated, and the notice at the top of the page depends on it.

## Not offered

| Missing | Why | What people see |
|---|---|---|
| Registration | People are invited. Open registration waits for OD-R5 | A note that accounts are opened by invitation |
| The request log of an application | Storing requests needs decisions on masking and retention | The page says that it is not connected |
| Exporting a report | The API has no export | Nothing. There is no button |
| Disabling a member of a merchant | Only staff disable accounts, because a person can belong to several merchants | Members can be removed |
| A second approver for staff actions | Not designed | Nothing |
| Real providers and cards | OD-P1 to OD-P4 | Card payment is shown as not available |

## Rules that both sides rely on

- **Merchant.** It is in the path. The API checks the membership on every request, and answers 404 for any other merchant.
- **Permissions.** `auth/session` lists what a person may do. Pages use it to hide what would be refused; the API decides.
- **Forged requests.** Every change sends `X-XSRF-TOKEN` with the value of the `XSRF-TOKEN` cookie. Angular does this by itself.
- **Days.** `from` and `to` are Mozambican days.
- **Trace ID.** It is in the body of an error only.
- **Phone endings.** They choose the result of a simulated payment. The [mock provider](../integrations/mock-provider.md) lists them.

Finance staff still need to confirm how the success rate treats payments in progress.
