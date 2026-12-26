# Identity module

**Owns:** the people who sign in, their roles and permissions, their sessions and their membership of merchants.

**Does not own:** API credentials for applications, which belong to [Merchants](../Merchants/README.md).

**Offers other modules:** the check of a session, the membership of a merchant with its permissions, and the invitation of an owner. The API host uses them for every request, so other modules see only permissions.

**Rules to protect**

- A user sees only merchants they belong to. Another merchant looks as if it did not exist.
- A merchant always keeps at least one owner, and AlvorPay at least one staff administrator.
- Passwords, session tokens, email links and recovery codes are stored as hashes, and authenticator keys encrypted.
- An authenticator code, recovery code or link works once.
- Disabling a user or changing a password ends sessions on the next request.
- No answer or delay reveals whether an address has an account.
- Role and membership changes produce audit records.

## How it works

`RolePermissions` maps each role to its permissions. Endpoints ask for a permission, never for a role.

Emails are rows in `email_links`. `EmailLinkWorker` creates the token just before it sends the message, so the database never holds a usable link.

[Authentication and access](../../../docs/api/authentication.md) describes the endpoints, and [ADR-016](../../../docs/decisions/ADR/ADR-016.md) the decision.

**Not built yet:** passkeys, which ADR-016 also allows.
