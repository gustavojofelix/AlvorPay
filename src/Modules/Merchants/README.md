# Merchants module

**Owns:** merchants with their business details and verification, their applications, API credentials, enabled payment methods and payment limits.

**Offers other modules:** resolution of an API credential to a merchant and application, the owner of an application, what an application may do with payments, and the names of merchants.

**Does not own:** portal users ([Identity](../Identity/README.md)) or provider behaviour ([Providers](../Providers/README.md)).

**Rules to protect**

- An API secret is shown once at creation and stored only as a secure hash ([ADR-010](../../../docs/decisions/ADR/ADR-010.md)).
- An application has at most two active API keys.
- Sandbox credentials can never reach production providers.
- A merchant has no payment methods until staff enable them. Disabling one blocks new payments only.
- Suspending a merchant blocks new payments but leaves existing ones traceable and able to complete.

- Changing the legal name or tax number is refused once verification was requested.
- Real payments need a verified merchant. The sandbox does not.

## Verification

A merchant fills in its details and asks for verification. Staff check them outside AlvorPay, then accept them or send them back with a reason. This records a decision; it is **not** a due-diligence process. Which checks and documents the law requires is open.

A deployment is either a sandbox or live ([ADR-010](../../../docs/decisions/ADR/ADR-010.md)), so an application exists in one of the two, not in both.

**Open:** merchant due-diligence duties (OD-R5) and ownership of provider accounts (OD-P5), in [open decisions](../../../docs/decisions/open-decisions.md).
