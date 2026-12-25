# Merchants module

**Owns:** merchants, their applications, API credentials, enabled payment methods and onboarding status.

**Offers other modules:** resolution of an API credential to a merchant, application and environment.

**Does not own:** portal users ([Identity](../Identity/README.md)) or provider behaviour ([Providers](../Providers/README.md)).

**Rules to protect**

- An API secret is shown once at creation and stored only as a secure hash.
- Sandbox credentials can never reach production providers.
- Suspending a merchant blocks new payments but leaves existing ones traceable and able to complete.

**Open:** merchant due-diligence duties (OD-R5) and ownership of provider accounts (OD-P5), in [open decisions](../../../docs/decisions/open-decisions.md).
