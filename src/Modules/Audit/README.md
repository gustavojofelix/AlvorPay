# Audit module

**Owns:** the append-only record of administrative and security-relevant actions: who did what, to which resource, when and from where.

**Does not own:** payment transition history, which [Payments](../Payments/README.md) keeps with the payment.

**Rules to protect**

- Entries cannot be edited or deleted. A database trigger enforces this for every database user.
- Entries never contain secrets, and personal data is redacted.
- An action and its audit record are saved together or not at all.

## Recording an action

Call `Outbox.Record` from the Contracts project in the same transaction as the action. The worker must run an outbox dispatcher for your module. The worker stores it, so the entry appears shortly afterwards.

The entries have no automatic tenant filter, because some platform actions have no merchant. Any code that shows them to a merchant must filter by merchant itself.
