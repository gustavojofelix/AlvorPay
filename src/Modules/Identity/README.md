# Identity module

**Owns:** portal users, their roles and permissions, and membership of merchants.

**Does not own:** API credentials for applications, which belong to [Merchants](../Merchants/README.md).

**Rules to protect**

- A user sees only merchants they belong to. Alvor staff access is explicit, limited and audited.
- Role and membership changes produce audit records.

**Not built yet.** [ADR-016](../../../docs/decisions/ADR/ADR-016.md) decides how portal users sign in.
