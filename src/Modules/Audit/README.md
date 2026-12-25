# Audit module

**Owns:** the append-only record of administrative and security-relevant actions: who did what, to which resource, when and from where.

**Does not own:** payment transition history, which [Payments](../Payments/README.md) keeps with the payment.

**Rules to protect**

- Entries cannot be edited or deleted through the application.
- Entries never contain secrets, and personal data is redacted.
- Sensitive actions fail if their audit entry cannot be stored durably.
