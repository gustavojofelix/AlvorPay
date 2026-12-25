# Providers module

**Owns:** provider adapters, capability configuration, provider authentication, error and status mapping, and inbound callback verification.

**Adapters:** only `MockPaymentProvider`, for local development and tests. `MpesaPaymentProvider`, `EmolaPaymentProvider` and `CardPaymentProvider` are planned.

**Does not own:** payment state. Adapters report normalised results; [Payments](../Payments/README.md) decides what they mean.

**Rules to protect**

- Provider request and response models never leave this module.
- An unverified callback never changes a payment.
- The mock provider cannot be enabled in production.
- An unsupported operation is refused before any provider call.

## Mock provider

The last three digits of the phone number choose what happens:

| Digits | Behaviour | Final status |
|---|---|---|
| 001 | The customer has too little money | `FAILED` |
| 002 | Accepted, then collected | `SUCCEEDED` |
| 003 | Collected, but the answer is lost | `SUCCEEDED` after a status check |
| 004 | The request never arrives | `FAILED` after a status check |
| 005 | Never gives a clear answer | Stays `PROCESSING` |
| 006 | Reports a different amount | Stays `PROCESSING`, with a review |
| 007 | The customer does not respond | `EXPIRED` |
| Any other | Collected at once | `SUCCEEDED` |

It keeps its records in memory. If the worker restarts, it forgets earlier payments and reports them as failed.

`Providers:Routes` maps a payment method to a provider code. A method without a route is not available.

See the [provider contract](../../../docs/integrations/provider-contract.md) and [provider capabilities](../../../docs/integrations/provider-capabilities.md).
