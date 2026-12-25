# Providers module

**Owns:** provider adapters, capability configuration, provider authentication, error and status mapping, and inbound callback verification.

**Planned adapters:** `MpesaPaymentProvider`, `EmolaPaymentProvider`, `CardPaymentProvider`, and `MockPaymentProvider` for local development and tests.

**Does not own:** payment state. Adapters report normalised results; [Payments](../Payments/README.md) decides what they mean.

**Rules to protect**

- Provider request and response models never leave this module.
- An unverified callback never changes a payment.
- The mock provider cannot be enabled in production.
- An unsupported operation is refused before any provider call.

See the [provider contract](../../../docs/integrations/provider-contract.md) and [provider capabilities](../../../docs/integrations/provider-capabilities.md).
