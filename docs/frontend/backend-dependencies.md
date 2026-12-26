# Backend dependencies of the frontend

The backend for almost every page now exists. **The portals are not connected to it yet**: they still use demo data or say that the service is unavailable. This page maps each gateway to its endpoints, and lists the differences that its HTTP class must handle.

Paths are under `/api/v1`. `{m}` stands for `portal/merchants/{merchantId}`. The OpenAPI document of a running API (`/openapi/v1.json`, in development only) has the exact contract.

## Gateways and endpoints

| Gateway | Endpoints | Differences |
|---|---|---|
| `AuthenticationGateway` | `GET auth/session`; `POST auth/sign-in`, `auth/sign-out`, `auth/password-reset-requests`, `auth/password-resets`; `GET portal/merchants` | Signing in has a second step, see below. The merchants with their names come from `portal/merchants`. `register` has no endpoint |
| `PaymentsGateway` | `GET {m}/payments`, `{m}/payments/{id}` | `amount` and `currency` are separate fields, as in the existing `PaymentDto` |
| `PaymentReportsGateway` | `GET {m}/reports/payments?from=&to=` | None. It adds `refunded` |
| `ApplicationsGateway` | `GET {m}/applications` | `merchant` is an object with `id` and `name` |
| `ApiKeysGateway` | `GET`, `POST {m}/applications/{id}/keys`; `DELETE …/keys/{keyId}` | Needs the merchant ID too. Creating answers with `id` and `key` |
| `WebhooksGateway` | `{m}/webhooks`, `{m}/webhook-deliveries` | Works by webhook ID. The gateway passes only an application ID, so read the list and choose by `applicationId`. It also needs the merchant ID |
| `SandboxGateway` | `POST {m}/test-payments`; `GET {m}/payments` | Answers with the payment, not with a recorded exchange. The page can build one from its own request |
| `RequestLogsGateway` | None | Not built, see below |
| `MerchantAdministrationGateway` | `admin/merchants`, `admin/applications` | `merchant` is an object. Changing a method is `PUT …/payment-methods/{method}` with `isEnabled` |
| `MonitoringGateway` | `GET admin/payments`, `admin/reviews`, `admin/dashboard/*`; `POST admin/reviews/{id}/closing` | The overview needs three requests: `admin/dashboard/payments`, `/merchants` and `/webhooks`. The provider of each method is in `methods` of the first |
| `AuditGateway` | `GET admin/audit-entries?merchantId=` | None |
| `CheckoutGateway` | `GET checkout/sessions/{id}`; `POST checkout/sessions/{id}/payments` | None |

Two differences concern several pages:

- **Review reasons** arrive as `OUTCOME_UNKNOWN`, like every other value of the API. The table of texts in the portal uses `OutcomeUnknown`.
- **Filters** use the same names as the answers: `merchantReference`, `status`, `method`, `merchantId`, `from` and `to`.

## Pages that are still missing

| Page | Endpoint that waits for it |
|---|---|
| Second factor: setting up the app, entering a code, recovery codes | `POST auth/second-factor/setup`, `auth/second-factor` |
| `/accept-invitation?token=` | `POST auth/invitations/accept` |
| `/reset-password?token=` | `POST auth/password-resets` |
| `/verify-email?token=` | `POST auth/email-verifications` |
| Members of a merchant | `{m}/members` |
| Merchant details and verification | `PUT {m}`, `POST {m}/verification-requests` |
| Refunds and cancellation | `{m}/payments/{id}/refunds`, `{m}/refunds`, `{m}/payments/{id}/cancellation` |
| Status history of a payment | `GET {m}/payments/{id}/events` |
| Invoices of a merchant | `{m}/billing/invoices`, `{m}/billing/subscription` |
| Staff: users, reconciliation, billing, verification, limits, providers | `admin/users`, `admin/reconciliation`, `admin/billing`, `admin/merchants/{id}/verification` and `/limits`, `admin/providers` |

The links in emails lead to the first three addresses, so nobody can accept an invitation in the portal until those pages exist. Until then, use the API directly.

## Not built in the backend

- **Registration.** People are invited. Open registration waits for OD-R5.
- **The request log.** Storing requests for merchants needs decisions on masking and retention first.
- **A second approver** for sensitive actions.
- **Card payments**, which wait for an acquirer (OD-P3).

## Answers to earlier questions

| Question | Answer |
|---|---|
| How does a user choose a merchant? | By its ID in the path. The API checks the membership on every request, and answers 404 for any other merchant |
| Which days do totals use? | Mozambican days. Amounts are integers in minor units |
| Which cookie and header protect against cross-site request forgery? | `XSRF-TOKEN` and `X-XSRF-TOKEN`, the names that Angular uses by itself |
| Which methods may a portal offer? | Those in `paymentMethods` of the merchant |
| Will the sandbox keep the phone endings? | Yes, while it uses the [mock provider](../integrations/mock-provider.md), which has more of them now |
| Who does the audit log name? | `user:{ID}` for a person, and `admin-cli:{name}` for a command |
| May a failed checkout payment be followed by another? | Yes, in the same session. The other [rules](../api/checkout.md) are settled too |

Finance staff still need to confirm how the success rate treats payments in progress, and the public address of the API is undecided.

## Connecting a gateway

1. Write an HTTP class that extends the gateway, and a contract test for it.
2. Provide it in `src/environments/environment.ts` of each application that uses it, instead of the unavailable one.
3. Serve the portal and `/api` from one origin. In development, use the proxy of the Angular server. The session cookie works on `http://localhost` in current browsers.
4. Update this page.
