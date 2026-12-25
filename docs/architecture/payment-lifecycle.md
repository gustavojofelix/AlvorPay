# Payment lifecycle

CLAUDE.md fixes the seven payment statuses. The transitions below are the proposed interpretation and need approval before Phase 3 (OD-T7 in [open decisions](../decisions/open-decisions.md)).

## Statuses

| Status | Meaning | Final |
|---|---|---|
| `CREATED` | Recorded by AlvorPay; nothing sent to a provider | No |
| `PENDING` | Submission has started, or the customer still has to act | No |
| `PROCESSING` | The provider is working on it, or the outcome is unknown | No |
| `SUCCEEDED` | Provider evidence confirms the money was collected | Yes |
| `FAILED` | Provider evidence confirms the money was not collected, or it was never submitted | Yes |
| `EXPIRED` | The time limit passed and no collection can still occur | Yes |
| `CANCELLED` | Cancelled before collection could occur | Yes |

## Transitions

```mermaid
stateDiagram-v2
    [*] --> CREATED
    CREATED --> PENDING: submission starts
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
3. **Time alone cannot expire a submitted payment.** The customer might still pay. AlvorPay first needs evidence that no collection occurred.
4. **Record before calling.** `PENDING` and the payment attempt are saved before the provider call, so a crash leaves a trace to investigate.
5. **Never resubmit blindly.** If an attempt might have reached the provider, find out its outcome before sending another. A second submission could charge the customer twice.
6. **Check the evidence.** Amount, currency and reference must match the payment. A mismatch raises a discrepancy and does not complete the payment.
7. **Repeats are harmless.** The same evidence received twice causes one transition.

Each transition records the previous and new status, UTC time, cause, evidence source and trace ID. Concurrent updates use optimistic concurrency, and the loser reloads and re-evaluates.

## Success after a final status

A provider may report success for a payment already marked `FAILED`, `EXPIRED` or `CANCELLED`. The customer has then been charged, so the message must never be discarded.

**Proposal:** keep the final status, store the evidence, raise a high-priority discrepancy, and resolve it through an audited action such as a refund or a controlled correction. The alternative is to allow an automatic move to `SUCCEEDED`, which is simpler for finance staff but breaks the promise to merchants that final statuses do not change. OD-T7 covers this choice.

## If a status stays unknown

Status checks repeat with increasing delays. After a configured limit the payment goes to a manual review queue and remains `PROCESSING`. A provider without status queries relies on callbacks and reconciliation, so its payments may stay unresolved for longer. Merchants need to know that before enabling it.

## Refunds

Refunds are separate records linked to a successful payment. Proposed statuses are `REQUESTED`, `PROCESSING`, `SUCCEEDED` and `FAILED`.

- The payment stays `SUCCEEDED`; the refunded amount is reported alongside it.
- The amounts of refunds that are requested, processing or successful count against the limit. Only a confirmed failure releases its amount.
- Creating a refund locks or version-checks the payment, so concurrent requests cannot exceed the limit.
- The provider's verified capabilities decide whether a full or partial refund is possible.

## Settlement

Settlement is tracked by Reconciliation. `SUCCEEDED` means the customer paid; it does not mean the merchant has received the funds.
