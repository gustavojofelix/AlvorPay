# Providers module

**Owns:** provider adapters, capability configuration, provider authentication, error and status mapping, and inbound callback verification.

**Adapters:** only `MockPaymentProvider`, for local development and tests. `MpesaPaymentProvider`, `EmolaPaymentProvider` and `CardPaymentProvider` are planned. `ProviderCatalogue` lists them as not implemented, so they cannot be enabled.

**Does not own:** payment state. Adapters report normalised results; [Payments](../Payments/README.md) decides what they mean.

**Rules to protect**

- Provider request and response models never leave this module.
- An unverified callback never changes a payment.
- The mock provider cannot be enabled in production.
- An unsupported operation is refused before any provider call.

## Mock provider

It simulates every outcome, chosen by the phone number or the refund's amount. See [mock provider](../../../docs/integrations/mock-provider.md).

## Routing and health

`Providers:Routes` maps a payment method to a provider code. A method without a route is not available. Staff can turn a provider off for new payments; those under way continue.

`ProviderHealth` counts calls without an answer from every worker: one makes a provider `DEGRADED`, five in a row `DOWN`. This informs staff and never stops payments by itself.

See the [provider contract](../../../docs/integrations/provider-contract.md) and [provider capabilities](../../../docs/integrations/provider-capabilities.md).
