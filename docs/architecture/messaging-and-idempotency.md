# Messaging and idempotency

Networks fail between "sent" and "confirmed". AlvorPay assumes that any request, message or callback can arrive more than once, late or out of order.

## Four places duplicates occur

| Where | Protection |
|---|---|
| Client repeats an API request | `Idempotency-Key`, see [ADR-007](../decisions/ADR/ADR-007.md) |
| Broker redelivers a message | Inbox record saved in the same transaction as the effect |
| Provider repeats a callback | Unique constraint on provider and provider event identity |
| Merchant receives a repeated webhook | Stable event ID so the merchant can ignore repeats |

## Outbox

A change and the messages it causes are saved in one database transaction. A dispatcher then publishes the messages to RabbitMQ. If the broker is down, messages wait. If the dispatcher crashes after publishing, the message is sent again and the consumer ignores the repeat. [ADR-006](../decisions/ADR/ADR-006.md) records this decision.

## Provider submission is the dangerous case

An inbox cannot protect a call to an external system: the process can crash after the provider receives the request but before the result is saved. The worker therefore:

1. Claims a due payment, saves an attempt with a stable, unique reference, and commits.
2. Calls the provider with that reference.
3. Saves the normalised result.

If the worker picks up a payment that already has an attempt, it does **not** call the submission operation again. It checks the status, and opens a review if the outcome stays unclear. This work is driven by the database, not by messages ([ADR-011](../decisions/ADR/ADR-011.md)). HTTP retry policies must follow the same rule: retry status queries freely, but retry a submission only when it certainly never left AlvorPay or the provider documents safe repetition.

Webhooks work the same way, except that sending one again is harmless. An attempt cut short by a crash is therefore repeated.

## Consumer rules

- Use the event ID to detect repeats.
- Accept events out of order. Judge a transition against the current state, not the expected sequence.
- Retry temporary faults with increasing delays; send permanent faults to a dead-letter queue.
- Alert on dead letters. In a payment system, each one may represent somebody's money.
- Never put secrets or full personal data in a message.

## Event contracts

Events have an ID, type, version, UTC time, trace ID and merchant and application IDs. Add optional fields freely. Any breaking change needs a new version published alongside the old one until every consumer has moved.

## How it is built

The RabbitMQ client is used directly ([ADR-009](../decisions/ADR/ADR-009.md)), inside the Infrastructure building block.

| Queue or exchange | Purpose |
|---|---|
| `alvorpay.events` | Exchange that receives every event. The routing key is the event name and version, such as `payments.payment-succeeded.v1` |
| `alvorpay.unrouted` | Queue for events that no consumer has bound to, so they are kept and visible |
| `<queue>` | One queue for each consumer |
| `<queue>.retry.<milliseconds>` | Holds a failed message until its next attempt |
| `<queue>.dead` | Dead letters, kept until someone resolves them |

Behaviour to know when writing or operating a consumer:

- By default a message has four attempts: the first, then after 5 seconds, 30 seconds and 5 minutes.
- Throw `PermanentMessageException` when a retry cannot help. The message is dead-lettered at once.
- The queue name identifies the consumer in the inbox. Renaming a queue makes old events look new.
- The outbox never abandons a message. If the broker refuses one, it is retried with delays of up to 5 minutes.
- The worker declares the queues of all its consumers before it publishes anything. If a consumer ever moves to another process, deploy that process before the publisher.
- Unused queues must be removed by hand.

Alert on `alvorpay.outbox.oldest_pending_age`, on `alvorpay.consumer.messages` with the outcome `dead_lettered`, and on any message in `alvorpay.unrouted`.

The worker removes published outbox rows after 30 days and inbox records after 90. A message sent again after its inbox record is gone looks new, so do not replay dead letters older than that without checking their effect.
