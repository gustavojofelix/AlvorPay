# Identity module

**Owns:** portal users, their roles and permissions, and membership of merchants.

**Does not own:** API credentials for applications, which belong to [Merchants](../Merchants/README.md).

**Rules to protect**

- A user sees only merchants they belong to. Alvor staff access is explicit, limited and audited.
- Role and membership changes produce audit records.

**Open:** how portal users authenticate (OD-T9 in [open decisions](../../../docs/decisions/open-decisions.md)).
