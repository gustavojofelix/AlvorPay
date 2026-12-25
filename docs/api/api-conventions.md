# API conventions

These conventions apply to every endpoint. The generated OpenAPI document is the authoritative contract for endpoints that exist. Planned paths and names can still change.

## Basics

- Base path: `/api/v1`, over HTTPS
- JSON with camelCase properties
- UTC timestamps in ISO 8601 format
- UUID identifiers
- Uppercase status and payment method values, such as `SUCCEEDED` and `MPESA`

## Money

Amounts are integers in minor units with an explicit currency. This object means 150.00 MZN:

```json
{ "amount": 15000, "currency": "MZN" }
```

See [ADR-005](../decisions/ADR/ADR-005.md).

## Resources

| Method and path | Purpose | Available |
|---|---|---|
| `GET /api/v1/applications/current` | Check an API key and see its application, merchant and enabled payment methods | Yes |
| `POST /api/v1/payments` | Create a payment | Yes |
| `GET /api/v1/payments/{id}` | Read a payment | Yes |
| `GET /api/v1/payments` | List payments | Yes |
| `POST /api/v1/payments/{id}/refunds` | Request a refund | Phase 6 |
| `GET /api/v1/refunds/{id}` | Read a refund | Phase 6 |

## Creating a payment

```http
POST /api/v1/payments
Authorization: Bearer {key}
Idempotency-Key: order-1042-payment-1
Content-Type: application/json

{
  "merchantReference": "ORDER-1042",
  "amount": 15000,
  "currency": "MZN",
  "method": "MPESA",
  "customerPhoneNumber": "258841234567"
}
```

The answer is `201 Created` with the status `PENDING`, before the customer has been asked to pay. Read the payment until its status is `SUCCEEDED`, `FAILED`, `EXPIRED` or `CANCELLED`. [Webhooks](webhooks.md) announce the final status, so you do not have to keep asking.

- Several payments can share a `merchantReference`, so check for an earlier success before charging for the same order again.
- `PROCESSING` can last for hours if a provider gives no clear answer. Do not treat it as a failure or start another payment, because the customer may already have paid.
- Phone numbers are masked in responses.
- An application sees only its own payments, even within one merchant.

## Authentication

Send the API key as `Authorization: Bearer {key}`. The key determines the merchant and application, and works in one environment only. A missing or invalid key always gives the same 401 response.

When a merchant is suspended, its keys still work for reading, but it cannot start payments.

## Idempotency

Creating a payment or refund requires an `Idempotency-Key` header. Reuse the key when retrying the same request, and use a new key for a new payment. A key has 1 to 100 visible characters, belongs to one application and is remembered for seven days. [ADR-007](../decisions/ADR/ADR-007.md) records the decision.

| Situation | Answer |
|---|---|
| Same key and same request | The original answer, with the header `Idempotency-Replayed: true`. Read the payment for its current status |
| The first request is still running | 409 `IDEMPOTENCY_KEY_IN_PROGRESS`; try again shortly |
| Same key, different request | 422 `IDEMPOTENCY_KEY_REUSED` |
| The first request was refused | The key is not used up |

## Errors

Errors use the standard problem details format (RFC 9457) with a stable `code` and a `traceId`:

```json
{
  "type": "https://example.invalid/errors/validation",
  "title": "The request is invalid.",
  "status": 400,
  "code": "VALIDATION_FAILED",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736",
  "errors": { "amount": ["Must be greater than zero."] }
}
```

| Status | Use |
|---|---|
| 400 | Invalid input, or a missing idempotency key |
| 401 | Missing or invalid credentials |
| 403 | Valid credentials without permission for the operation |
| 404 | Resource absent, or owned by another merchant or application |
| 409 | State conflict, or the same key is still being processed |
| 422 | Valid input that breaks a business rule, or a key reused with a different body |
| 429 | Rate limit exceeded |
| 500, 503 | Fault inside AlvorPay |

Codes specific to payments are `MERCHANT_SUSPENDED` (403), `PAYMENT_METHOD_NOT_AVAILABLE` (422, not offered by AlvorPay at the moment), `PAYMENT_METHOD_NOT_ENABLED` (422, not enabled for your merchant) and the two idempotency codes above.

Client code should branch on `code`, not on the text. Errors never expose exceptions, SQL or raw provider responses.

A 429 response has a `Retry-After` header with the number of seconds to wait.

A failed payment is not an API error. The request succeeds and the payment has the status `FAILED` with a normalised reason.

## Lists

Lists use cursor pagination, newest first, because offset pages shift as payments arrive. Send `limit` (1 to 100, default 20), then send the `nextCursor` of each answer as `cursor` until it is null. Payments can also be filtered by `merchantReference`.

## Compatibility

Within `v1`, adding optional request fields, response fields or endpoints is compatible, and clients must ignore unknown fields. Removing or renaming a field, changing its meaning or adding a required one needs a new version. Adding a payment status is treated as breaking.
