# Merchant webhooks

AlvorPay will send signed webhooks when a payment or refund changes. This page sets the design for Phase 4; header names and timings are proposals.

## Event format

```json
{
  "id": "0197f3a2-6c1e-7b4d-9a55-3f0c8e2d1b76",
  "type": "payment.succeeded",
  "apiVersion": "v1",
  "createdAt": "2026-01-15T09:30:00Z",
  "data": { "paymentId": "0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30", "status": "SUCCEEDED" }
}
```

The payload is small on purpose. Merchants can fetch the payment for its full current state.

## Signature

| Header | Content |
|---|---|
| `AlvorPay-Event-Id` | Event ID, unchanged across retries |
| `AlvorPay-Timestamp` | Unix time of this delivery attempt |
| `AlvorPay-Signature` | `v1=` followed by the hexadecimal HMAC-SHA256 |

The signed text is the timestamp, a full stop and the raw request body: `{timestamp}.{rawBody}`.

A receiver should:

1. Calculate the signature over the raw body, before parsing it.
2. Compare signatures in constant time.
3. Reject old timestamps; five minutes is the proposed limit.
4. Ignore event IDs already processed.
5. Respond quickly and do slow work afterwards.

During secret rotation, the signature header carries one value for each active secret.

## Delivery

- Any 2xx response counts as delivered. Everything else, including a redirect, is a failure.
- Failed deliveries retry with exponential backoff and random variation.
- After the last attempt, the event moves to a dead-letter list and can be sent again from the portal.
- Every attempt records the time, response status and duration. Stored response bodies are truncated.
- Delivery is at least once, and order is not guaranteed.

The number of attempts, total retry period and timeout will be set in Phase 4.

## Endpoint safety

Endpoints must use HTTPS and resolve to public addresses. AlvorPay checks the address when it connects, not only at registration, because DNS can change.
