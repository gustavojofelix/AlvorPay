# Reconciliation module

**Owns:** imported provider statements, matching runs, discrepancies and settlement status.

**Does not own:** payment state. It reports discrepancies through a contract; [Payments](../Payments/README.md) applies any resulting transition under its own rules.

**Rules to protect**

- Imported provider records are kept unaltered.
- Importing the same statement twice has no additional effect.
- A discrepancy stays visible until it is resolved, with the person and reason recorded.
- Settlement status stays separate from payment status.

**Open:** statement formats and access depend on each provider agreement (OD-P1 to OD-P3 in [open decisions](../../../docs/decisions/open-decisions.md)).
