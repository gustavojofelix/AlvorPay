# Authentication and access

The path decides how a request is authenticated. A credential for one part never works in another.

| Path under `/api/v1` | For | Credential |
|---|---|---|
| `/payments`, `/refunds`, `/checkout-sessions`, `/applications` | A merchant's server | API key |
| `/checkout/sessions` | A customer's browser | The unguessable session ID |
| `/provider-callbacks` | Payment providers | Proof checked by the provider's adapter |
| `/auth` | Anyone with an account | Session cookie, where needed |
| `/portal/merchants/{merchantId}` | Members of the merchant | Session cookie |
| `/admin` | Alvor staff | Session cookie |

## API keys

Send `Authorization: Bearer {key}`. A key looks like `alvp_sandbox_…` or `alvp_live_…`, and each deployment accepts only one of the two kinds. It is shown once and stored as a hash ([ADR-010](../decisions/ADR/ADR-010.md)).

A key has one or more scopes: `payments:read`, `payments:write`, `refunds:read`, `refunds:write` and `checkout:write`. A key can never manage people, keys or webhooks. Using it for something outside its scopes gives a 403.

An application has at most two active keys. To replace one without downtime, rotate it, change your server and then revoke the old one.

## Signing in

There is no open registration. Staff invite the first owner of a merchant, and owners and administrators invite the others.

1. `POST /auth/sign-in` with `email` and `password` sets the session cookie. The answer's `nextStep` says what is missing.
2. `SET_UP_AUTHENTICATOR`: `POST /auth/second-factor/setup` returns the key for an authenticator app.
3. `ENTER_CODE`, or after the setup: `POST /auth/second-factor` with `code`. The first time, the answer contains recovery codes, which are shown once.
4. `COMPLETE`: the session works. `GET /auth/session` shows who is signed in.

Until the second factor is confirmed, every other request answers 401 `SECOND_FACTOR_REQUIRED`.

| Rule | Value |
|---|---|
| Password | At least 12 characters, and not a common one |
| Wrong passwords or codes | The account locks for 15 minutes after five |
| Session | Ends after 30 minutes without use, and after 12 hours in any case |
| Invitation link | Works once, for 3 days |
| Password link | Works once, for 30 minutes |

Changing a password ends the other sessions. Disabling a user ends all of them at once. No answer reveals whether an address has an account.

## Requests that change something

The browser also gets a cookie named `XSRF-TOKEN`. Send its value in the header `X-XSRF-TOKEN` with every `POST`, `PUT` and `DELETE` of a signed-in person. Angular does this by itself. Without it the answer is 403 `FORGERY_TOKEN_INVALID`.

The portals and the API share one origin ([ADR-015](../decisions/ADR/ADR-015.md)). The API therefore sends no CORS headers, and a page of another origin cannot read its answers.

## Roles

`GET /api/v1/admin/roles` lists every role with its exact permissions. Roles are fixed in code, so a change is reviewed.

| Merchant role | May |
|---|---|
| Owner | Everything, and appoint other owners |
| Administrator | Everything except appointing owners |
| Developer | Read, manage applications, keys and webhooks, and create or cancel payments |
| Finance | Read, refund and see invoices |
| Viewer | Read the profile, payments, refunds, reports and applications |

| Staff role | May |
|---|---|
| Administrator | Everything |
| Operations | Manage merchants, reviews and webhooks; read reconciliation and the audit log |
| Finance | Run reconciliation, manage billing and close reviews |
| Support | Read merchants, payments, providers and webhooks |

A staff role gives no access to the portal of a merchant, and a merchant role gives none to the administration. A merchant that a person does not belong to answers 404, as if it did not exist.
