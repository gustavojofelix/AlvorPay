# Merchant webhooks

AlvorPay sends a signed request to your application when something happens to a payment or refund. [ADR-012](../decisions/ADR/ADR-012.md) records the design.

A member with the developer, administrator or owner role registers the address in the portal, one for each application. You receive a signing secret that starts with `whsec_`. It is shown once. Alvor staff can also do it with the admin program.

The address and events can be changed at any time, and the secrets stay the same. Events that are waiting go to the new address.

A paused webhook sends nothing. Its events are kept, and are sent once it is resumed.

## Events

| Type | Meaning |
|---|---|
| `payment.succeeded` | The customer paid |
| `payment.failed` | The customer was not charged |
| `payment.expired` | The payment ran out of time, and the customer was not charged |
| `payment.cancelled` | The payment was cancelled before the customer was charged |

A new webhook receives those four. You can choose these instead or as well:

| Type | Meaning |
|---|---|
| `payment.created`, `payment.pending`, `payment.processing` | The payment moved on, without a result yet |
| `refund.created`, `refund.processing` | A refund was requested or is under way |
| `refund.succeeded` | The customer got the money back |
| `refund.failed` | No money was given back |

```json
{
  "id": "0197f3a2-6c1e-7b4d-9a55-3f0c8e2d1b76",
  "type": "payment.succeeded",
  "apiVersion": "v1",
  "createdAt": "2026-01-15T09:30:00Z",
  "data": { "paymentId": "0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30", "status": "SUCCEEDED" }
}
```

The content is small on purpose. Read the payment through the API for its amount and reference. Ignore event types and fields that you do not know, because new ones can be added.

For a refund, `data` also has a `refundId`, and `status` is the status of the refund. Only what happens after the webhook was registered is announced.

Events can overtake each other, so `payment.processing` can arrive after `payment.succeeded`. Never go back from a final status.

## Checking a request

| Header | Content |
|---|---|
| `AlvorPay-Event-Id` | Event ID, the same every time this event is sent |
| `AlvorPay-Timestamp` | Unix time of this attempt, in seconds |
| `AlvorPay-Signature` | `v1=` followed by the signature in lowercase hexadecimal |

The signature is the HMAC-SHA256 of `{timestamp}.{rawBody}`. The key is the whole secret as text, including `whsec_`.

1. Calculate the signature over the raw body, before parsing it.
2. Compare it in constant time. While a secret is being replaced, the header has two values separated by a comma, and one match is enough.
3. Reject a timestamp more than five minutes old.
4. Ignore an event ID that you have already processed.
5. Answer with a 2xx status within ten seconds, and do slow work afterwards.

To test your code, the secret `whsec_test`, the timestamp `1767261600` and the body `{"id":"1"}` give:

```text
v1=0f65c88a9f4b97fde6989c5e644d682daf513f4103e018bf51d3170cded1e794
```

## Delivery

- Any 2xx status counts as delivered. Everything else is a failure, including a redirect.
- A failed delivery is repeated after 10 seconds, 1, 5 and 15 minutes, then 1, 2, 4, 8 and 12 hours. Up to 20% is added to each wait.
- After ten failures, AlvorPay stops. Once your server works, you can send the event again from the portal, where you also see every attempt.
- An event can arrive more than once, and events can arrive in any order.
- AlvorPay keeps the time, status and duration of every attempt, and the first 500 bytes of an unsuccessful answer. Do not put personal data in error pages.

If you miss an event, read the payment. The API always has the current status.

## Replacing a secret

1. Ask for a second secret. Both now sign every request.
2. Change your application to use the new one.
3. Ask for the old one to be revoked.

## Address rules

The address must use https with a certificate that browsers accept, and a domain name that leads to the public internet. AlvorPay checks this every time it connects.
