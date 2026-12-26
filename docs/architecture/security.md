# Security architecture

The controls on this page are implemented, except where it says otherwise. None implies PCI DSS or other certification, and nobody outside the project has reviewed them.

## Main threats

| Threat | Control |
|---|---|
| A merchant reads another merchant's data | Scoping on every query, plus tests that attempt cross-merchant access |
| A stolen API secret | Hashed storage, scopes, rotation, revocation and rate limits. Usage alerts are not built |
| A forged provider callback | Verification in the adapter, or a status query where the provider cannot prove its messages |
| A replayed request or webhook | Idempotency keys, signed timestamps and unique event IDs |
| Webhook URL aimed at internal systems | HTTPS only, blocked private address ranges checked at connection time, no redirects |
| Staff misuse | Separate roles, a second factor and audit records. A second approver is not built |
| Secrets or personal data in logs | Personal data is never passed to the logs, and SQL is logged without its values |
| Card data exposure | No card payments yet. Later a page of the acquirer, so card details never reach AlvorPay |
| Another website acting for a signed-in person | Strict cookies, a token for every change and no CORS |
| A stolen database copy | Passwords, keys, sessions and links are hashed; signing secrets and authenticator keys are encrypted |

## Credentials

Different secrets need different storage:

| Secret | Storage | Reason |
|---|---|---|
| Merchant API secrets | Secure hash | AlvorPay only needs to verify them |
| Webhook signing secrets | Encrypted with AES-256-GCM, key held in the secrets manager | HMAC signing needs the original value, so a hash cannot work |
| Provider credentials | Secrets manager | Needed in original form and highly sensitive |
| Passwords, session tokens, email links and recovery codes | Secure hash | AlvorPay only needs to verify them |
| Authenticator keys | Encrypted with AES-256-GCM, with a key of their own | Checking a code needs the original value |

API secrets are randomly generated, displayed once and identified by a non-secret key ID. Two may be active at the same time so merchants can rotate without downtime. [ADR-010](../decisions/ADR/ADR-010.md) gives the details.

To replace the webhook encryption key, add the new one under another ID in `Webhooks:EncryptionKeys` and make it the `ActiveEncryptionKey` for the API, the worker and the admin program. Keep the old key until every secret that uses it has been revoked. The keys need a backup: without them, no webhook can be signed.

## People

Portal users sign in with a password and an authenticator app. [Authentication and access](../api/authentication.md) lists the rules and roles, and [ADR-016](../decisions/ADR/ADR-016.md) the decision. A merchant role gives no access to the administration, and a staff role none to a merchant's portal.

## Tenant isolation

The merchant and application of an API request come from the key, never from the request body. A person chooses a merchant in the path, and AlvorPay checks the membership on every request. A request for another merchant's resource returns 404, so it does not reveal that the resource exists.

Each request, message or command has one tenant, set once:

- **A merchant:** queries return only its rows, and saving a change to another merchant's row fails.
- **The platform:** a named operation that may cross merchants, such as looking up an API key.
- **None:** no merchant data is visible.

New merchant-owned entities implement `IMerchantOwned`; a test fails if one has no filter.

PostgreSQL repeats the check with row-level security, which also covers raw SQL. The API, worker and admin commands use a database account that cannot change tables, erase financial history or bypass row-level security, and they refuse any account that can bypass it. Only `AlvorPay.Admin migrate` uses the account that owns the tables.

This guards against mistakes in AlvorPay's own code. It does not stop an attacker who can run any SQL as the application account. [ADR-013](../decisions/ADR/ADR-013.md) gives the details and limits.

## Rate limits

| Who | Requests a minute |
|---|---|
| An application | 600 |
| A signed-in person | 300 |
| A network address that signs in, uses an email link or pays a checkout session | 10 |
| A network address that reads checkout pages, or sends provider callbacks | 600 |
| Any other network address | 60 |

`RateLimits` changes them. Each API instance counts separately, so the real limit grows with the number of instances. Behind a proxy, list it in `TrustedProxies`, or all clients share one address. Forwarded addresses from anyone else are ignored.

## Answers in a browser

Every answer forbids caching, framing, content sniffing and any script. The production API refuses requests without https and tells browsers to use nothing else. Requests larger than 1 MB are refused.

The web applications allow scripts, connections and images from their own origin only, and cannot be framed. Inline styles are allowed, because Angular adds the styles of components that way. Each application passes on only the parts of the API that it uses, so the administration is not reachable through the address of a merchant's portal. The access log of the web server leaves out queries, because the links in emails carry a token there.

## Callbacks

The adapter verifies the exact bytes before anything in them is trusted ([ADR-018](../decisions/ADR/ADR-018.md)). AlvorPay keeps the message ID, the outcome and the time. The raw message is not kept; an adapter for a real provider must decide what evidence it needs. If a provider offers no strong way to verify callbacks, a callback only prompts AlvorPay to query the provider for the true status.

## Card payments

Customers enter card details on a page hosted by a compliant acquirer. AlvorPay stores only references and safe display data that the acquirer permits. See [ADR-008](../decisions/ADR/ADR-008.md). The acquirer and a qualified assessor must confirm the resulting PCI DSS scope.

## Personal data

Phone numbers are masked in every answer. Customer names and email addresses are optional and shown only to the merchant and Alvor staff. Retention periods await legal advice (OD-R4 in [open decisions](../decisions/open-decisions.md)).

## Before production

- Threat model reviewed against the implemented design
- Container scanning in CI. Dependencies and secrets are scanned already
- Independent penetration test with findings resolved
- Credential rotation and incident response rehearsed
