# Payment lifecycle

CLAUDE.md fixes the seven payment statuses. The transitions below were adopted when Phase 3 began (OD-T7 in [open decisions](../decisions/open-decisions.md)).

## Statuses

| Status | Meaning | Final |
|---|---|---|
| `CREATED` | Recorded by AlvorPay; nothing sent to a provider | No |
| `PENDING` | Queued for submission, being submitted, or waiting for the customer | No |
| `PROCESSING` | The provider is working on it, or the outcome is unknown | No |
| `SUCCEEDED` | Provider evidence confirms the money was collected | Yes |
| `FAILED` | Provider evidence confirms the money was not collected, or it was never submitted | Yes |
| `EXPIRED` | The time limit passed and no collection can still occur | Yes |
| `CANCELLED` | Cancelled before collection could occur | Yes |

## Transitions

```mermaid
stateDiagram-v2
    [*] --> CREATED
    CREATED --> PENDING: queued
    CREATED --> FAILED: cannot be submitted
    CREATED --> CANCELLED: cancelled by merchant
    CREATED --> EXPIRED: time limit passed
    PENDING --> PROCESSING: accepted, or outcome unknown
    PENDING --> SUCCEEDED: success confirmed
    PENDING --> FAILED: failure confirmed
    PENDING --> CANCELLED: provider confirms cancellation
    PENDING --> EXPIRED: provider confirms no payment
    PROCESSING --> SUCCEEDED: success confirmed
    PROCESSING --> FAILED: failure confirmed
    PROCESSING --> EXPIRED: provider confirms no payment
    SUCCEEDED --> [*]
    FAILED --> [*]
    EXPIRED --> [*]
    CANCELLED --> [*]
```

## Rules

1. **Acceptance is not success.** A provider accepting a request moves the payment to `PROCESSING` at most.
2. **A timeout is not a failure.** It moves the payment to `PROCESSING` and starts a status check.
3. **Time alone cannot expire a submitted payment.** A payment still waiting for submission after 15 minutes expires, because no provider knows about it. Once submitted, the customer might still pay. AlvorPay first needs evidence that no collection occurred.
4. **Record before calling.** The payment attempt is saved before the provider call, so a crash leaves a trace to investigate.
5. **Never resubmit blindly.** If an attempt might have reached the provider, find out its outcome before sending another. A second submission could charge the customer twice.
6. **Check the evidence.** Amount, currency and reference must match the payment. A mismatch opens a review and does not complete the payment.
7. **Repeats are harmless.** The same evidence received twice causes one transition.

Each transition records the previous and new status, UTC time, cause, evidence source and trace ID. Concurrent updates use optimistic concurrency, and the loser reloads and re-evaluates.

## Cancelling

A payment that was never sent is cancelled at once. For any other, AlvorPay records the request and asks the provider, if it can cancel. Only the provider's confirmation leads to `CANCELLED`. If the customer paid first, the payment succeeds.

## Success after a final status

A provider may report success for a payment already marked `FAILED`, `EXPIRED` or `CANCELLED`. The customer has then been charged, so the message must never be discarded.

The final status stays, because merchants rely on it not changing, and a review records the evidence. The same happens when a provider reports a failure for a payment marked `SUCCEEDED`. A person then resolves it with the [runbook](../operations/runbooks.md#success-reported-after-a-final-status).

## If a status stays unknown

Status checks start after 5 seconds, and each delay is twice the last, up to an hour. After ten unclear answers, about 45 minutes, a review opens. The payment remains `PROCESSING` and the hourly checks continue. A provider without status queries relies on callbacks and reconciliation, so its payments may stay unresolved for longer. Merchants need to know that before enabling it.

## Reviews

A review marks a payment that a person must look at. Its reason is an unknown outcome, a different amount, a mismatched provider reference, or a contradiction of a final status. Refunds have the same reasons. Staff see the open ones at `GET /api/v1/admin/reviews` or with `AlvorPay.Admin list-payment-reviews`. They can close one with an explanation and an audit record, but only after the payment has a final status. A payment without one stays on the list, because the money is still unaccounted for. There is no way yet to set a final status by hand.

## Refunds

Refunds are separate records linked to a successful payment.

| Status | Meaning | Final |
|---|---|---|
| `PENDING` | Waiting to be sent to the provider | No |
| `PROCESSING` | Sent; the outcome is not known | No |
| `SUCCEEDED` | The provider confirms that the customer got the money back | Yes |
| `FAILED` | The provider confirms that no money was given back | Yes |

The worker handles a refund like a payment: save the attempt, call the provider, save the result. An unclear refund is never sent twice. It is checked again, and opens a review on the payment if it stays unclear.

- The payment stays `SUCCEEDED`; the refunded amount is reported alongside it.
- The amounts of refunds that are pending, processing or successful count against the limit. Only a confirmed failure releases its amount.
- Creating a refund locks the payment, so concurrent requests cannot exceed the limit.
- The provider's verified capabilities decide whether a full or partial refund is possible.

## Settlement

Settlement has its own status: `NOT_DUE`, then `AWAITING` once the payment succeeds. Nothing sets `SETTLED` until a partner supplies settlement records. `SUCCEEDED` means the customer paid; it does not mean the merchant has received the funds.
