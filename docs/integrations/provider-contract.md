# Provider contract

Every provider adapter follows this contract so Payments can work without knowing which provider is used. The C# interfaces are `IPaymentProvider`, which every adapter implements, and one for each optional operation: `IPaymentStatusQuery`, `IPaymentCancellation`, `IPaymentRefunds`, `IProviderCallbackReader` and `IPaymentStatements`. Only the [mock provider](mock-provider.md) implements them. Expect changes when the first real specification arrives.

## Operations

| Operation | Purpose | Availability |
|---|---|---|
| Submit payment | Start a collection | Required |
| Describe capabilities | State what is supported | Required |
| Query status | Find the outcome of a submission | Capability |
| Cancel | Stop a collection that waits for the customer | Capability |
| Verify and read callback | Turn a provider message into trusted evidence | Capability |
| Refund or reverse | Return money | Capability; full and partial are separate |
| Fetch statement | Supply reconciliation records | Capability |

Optional operations use separate interfaces. An adapter never implements an operation only to throw "not supported".

## Normalised results

| Result | Meaning | Effect on the payment |
|---|---|---|
| Succeeded | Confirmed collection | `SUCCEEDED`, once details match |
| Failed | Confirmed no collection | `FAILED` with a normalised reason |
| Accepted | Received, not finished | `PROCESSING` |
| Customer action needed | Prompt or redirect required | `PENDING` |
| Cancelled | Confirmed that it was stopped | `CANCELLED` |
| Expired | Confirmed that the customer did not pay in time | `EXPIRED` |
| Unknown | Timeout, broken connection or unrecognised response | `PROCESSING`, then investigation |

An unrecognised provider code is **unknown**, never failed. It also raises an alert so the mapping can be fixed.

## Adapter obligations

- Pass a stable AlvorPay reference on every submission.
- Set an explicit timeout of at most one minute and support cancellation. Cancelling locally does not cancel at the provider, so the result is unknown.
- Never retry a submission unless the provider documents that it is safe.
- Convert money exactly. Reject an amount the provider cannot represent.
- Keep the provider's code and reference for support, without exposing its models.
- Redact credentials, phone numbers and signatures in logs.

## Planned providers

`ProviderCatalogue` lists M-Pesa, e-Mola and cards as `NOT_IMPLEMENTED`. Staff see them, but they can be neither enabled nor routed to. To add one, write its adapter and contract tests, register it in `ProvidersModule` and change its entry.

## Before an adapter is accepted

1. The official specification and its version are linked.
2. Capabilities are recorded with evidence in [provider capabilities](provider-capabilities.md).
3. Shared contract tests pass (a class that inherits `PaymentProviderContract`), including timeout and unknown-response cases.
4. Every documented result code is mapped.
5. Callback verification is tested with forged and replayed messages.
6. The sandbox journey has been run and recorded.
