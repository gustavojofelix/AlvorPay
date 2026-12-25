# API conventions

These conventions apply to every endpoint. The generated OpenAPI document will become the authoritative contract once endpoints exist. Paths and names can still change until then.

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

## Planned resources

| Method and path | Purpose |
|---|---|
| `GET /api/v1/applications/current` | Check an API key and see its application. Available now |
| `POST /api/v1/payments` | Create a payment |
| `GET /api/v1/payments/{id}` | Read a payment |
| `GET /api/v1/payments` | List payments |
| `POST /api/v1/payments/{id}/refunds` | Request a refund |
| `GET /api/v1/refunds/{id}` | Read a refund |

Request and response fields are defined with each feature.

## Authentication

Send the API key as `Authorization: Bearer {key}`. The key determines the merchant and application, and works in one environment only. A missing or invalid key always gives the same 401 response.

When a merchant is suspended, its keys still work for reading, but it cannot start payments.

## Idempotency

Creating a payment or refund requires an `Idempotency-Key` header. Reuse the key when retrying the same request, and use a new key for a new payment. [ADR-007](../decisions/ADR/ADR-007.md) defines the behaviour.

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
| 404 | Resource absent, or owned by another merchant |
| 409 | State conflict, or the same key is still being processed |
| 422 | Valid input that breaks a business rule, or a key reused with a different body |
| 429 | Rate limit exceeded |
| 500, 503 | Fault inside AlvorPay |

Client code should branch on `code`, not on the text. Errors never expose exceptions, SQL or raw provider responses.

A 429 response has a `Retry-After` header with the number of seconds to wait.

A failed payment is not an API error. The request succeeds and the payment has the status `FAILED` with a normalised reason.

## Lists

Lists use cursor pagination with a maximum page size, newest first, because offset pages shift as payments arrive.

## Compatibility

Within `v1`, adding optional request fields, response fields or endpoints is compatible, and clients must ignore unknown fields. Removing or renaming a field, changing its meaning or adding a required one needs a new version. Adding a payment status is treated as breaking.
