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
| `POST /api/v1/payments/{id}/cancellation` | Cancel a payment | Yes |
| `GET /api/v1/payments/{id}/events` | See every status change | Yes |
| `POST /api/v1/payments/{id}/refunds` | Request a refund | Yes, where the provider supports it |
| `GET /api/v1/payments/{id}/refunds` | List the refunds of a payment | Yes |
| `GET /api/v1/refunds/{id}` | Read a refund | Yes |
| `POST /api/v1/checkout-sessions` | Let a customer [pay on AlvorPay's page](checkout.md) | Yes |
| `GET /api/v1/checkout-sessions/{id}` | Read a session and its latest payment | Yes |

These are for a merchant's server with an API key. The portals use `/api/v1/portal` and `/api/v1/admin` with a session; see [authentication and access](authentication.md).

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

Optional fields are `description`, `customerName`, `customerEmail`, `returnUrl`, `cancelUrl`, `metadata` (up to 20 values of your own, without personal data or secrets) and `expiresInMinutes`, which limits how long the payment may wait to be sent to the provider.

- Several payments can share a `merchantReference`, so check for an earlier success before charging for the same order again.
- `PROCESSING` can last for hours if a provider gives no clear answer. Do not treat it as a failure or start another payment, because the customer may already have paid.
- Phone numbers are masked in responses.
- An application sees only its own payments, even within one merchant.

## Cancelling a payment

A payment that was not sent to the provider yet is cancelled at once. Otherwise AlvorPay asks the provider, so the status does not change yet and `cancelRequestedAt` shows the request. **The payment can still succeed**, because the customer may be faster. If the provider cannot cancel, the answer is 422 `CANCELLATION_NOT_SUPPORTED`.

## Refunds

```http
POST /api/v1/payments/{id}/refunds
Idempotency-Key: order-1042-refund-1

{ "amount": 5000, "reason": "One item was out of stock" }
```

Leave out `amount` to refund everything that is left. The answer is `201 Created` with the status `PENDING`. A refund then becomes `PROCESSING` if its outcome takes longer, and ends as `SUCCEEDED` or `FAILED`.

- Only a `SUCCEEDED` payment can be refunded. It keeps that status, and `refundedAmount` shows how much was given back.
- Refunds never total more than the payment, even when several are requested at the same moment. A refund without a final result counts; a failed one does not.
- Whether a full or partial refund is possible depends on the provider of the payment.

## Settlement

`settlementStatus` says whether the money reached the merchant. It is separate from the payment status: `NOT_DUE` until a payment succeeds, then `AWAITING`. It never becomes `SETTLED` for now, because no settlement records are available.

## Authentication

Send the API key as `Authorization: Bearer {key}`. The key determines the merchant and application, and works in one environment only. A missing or invalid key always gives the same 401 response, and a key without the needed scope a 403. [Authentication and access](authentication.md) describes scopes and the sign-in of people.

When a merchant is suspended, its keys still work for reading, but it cannot start payments.

## Idempotency

Creating a payment, refund or checkout session requires an `Idempotency-Key` header. Reuse the key when retrying the same request, and use a new key for a new payment. A key has 1 to 100 visible characters, belongs to one application and is remembered for seven days. [ADR-007](../decisions/ADR/ADR-007.md) records the decision.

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

Codes that payments and refunds add to the two idempotency codes above:

| Code | Status | Meaning |
|---|---|---|
| `MERCHANT_SUSPENDED` | 403 | The merchant cannot start payments |
| `MERCHANT_NOT_VERIFIED` | 403 | Alvor must verify the merchant before real payments |
| `PAYMENT_METHOD_NOT_AVAILABLE` | 422 | AlvorPay does not offer it at the moment |
| `PAYMENT_METHOD_NOT_ENABLED` | 422 | Not enabled for your merchant or application |
| `AMOUNT_OUTSIDE_LIMITS`, `DAILY_LIMIT_REACHED` | 422 | A limit that Alvor set for the merchant |
| `PAYMENT_NOT_CANCELLABLE`, `CANCELLATION_NOT_SUPPORTED` | 422 | It has finished, or the provider cannot stop it |
| `PAYMENT_NOT_REFUNDABLE`, `REFUND_TOO_LARGE` | 422 | It did not succeed, or too little is left |
| `REFUND_NOT_SUPPORTED`, `PARTIAL_REFUND_NOT_SUPPORTED` | 422 | The provider cannot do it |
| `CONCURRENT_CHANGE` | 409 | Something else changed it at the same moment. Try again |

Client code should branch on `code`, not on the text. Errors never expose exceptions, SQL or raw provider responses.

A 429 response has a `Retry-After` header with the number of seconds to wait.

A failed payment is not an API error. The request succeeds and the payment has the status `FAILED` with a normalised reason.

## Lists

Lists use cursor pagination, newest first, because offset pages shift as payments arrive. Send `limit` (1 to 100, default 20), then send the `nextCursor` of each answer as `cursor` until it is null. Payments can also be filtered by `merchantReference`, `status`, `method`, and the days `from` and `to` in Mozambican time.

## Compatibility

Within `v1`, adding optional request fields, response fields or endpoints is compatible, and clients must ignore unknown fields. Removing or renaming a field, changing its meaning or adding a required one needs a new version. Adding a payment status is treated as breaking.
