# Merchants module

**Owns:** merchants, their applications, API credentials, enabled payment methods and onboarding status.

**Offers other modules:** resolution of an API credential to a merchant and application, the owner of an application, and whether a merchant may use a payment method.

**Does not own:** portal users ([Identity](../Identity/README.md)) or provider behaviour ([Providers](../Providers/README.md)).

**Rules to protect**

- An API secret is shown once at creation and stored only as a secure hash ([ADR-010](../../../docs/decisions/ADR/ADR-010.md)).
- An application has at most two active API keys.
- Sandbox credentials can never reach production providers.
- A merchant has no payment methods until staff enable them. Disabling one blocks new payments only.
- Suspending a merchant blocks new payments but leaves existing ones traceable and able to complete.

**Not built yet:** onboarding data.

**Open:** merchant due-diligence duties (OD-R5) and ownership of provider accounts (OD-P5), in [open decisions](../../../docs/decisions/open-decisions.md).
