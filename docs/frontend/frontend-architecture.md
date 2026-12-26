# Frontend architecture

The workspace is in [src/frontend/alvorpay](../../src/frontend/alvorpay/README.md). [ADR-014](../decisions/ADR/ADR-014.md) records why it looks this way.

## Applications

| Application | Port | State |
|---|---|---|
| `merchant-portal` | 4200 | For the people of a merchant. Dashboard, transactions, refunds, reports, applications, API keys, webhooks, team, billing and settings |
| `developer-portal` | 4201 | Documentation and API reference, open to everyone; sandbox, request log, API keys and webhooks after signing in |
| `admin-portal` | 4202 | For Alvor staff, without registration. Dashboard, merchants, applications, transactions, payment reviews, webhook deliveries, providers, reconciliation, billing, users, audit log and settings |
| `checkout` | 4203 | For customers, without sign-in. Method selection, waiting, success and failure at `/checkout/:sessionId` |

## Libraries

| Library | Type | Contains |
|---|---|---|
| `shared/models`, `shared/constants` | model | Money, errors, pages, locales, storage keys |
| `shared/utilities` | util | Money, number and date formatting; calendar ranges |
| `shared/api-contract` | model | The types of the API, generated from `docs/api/openapi.json` |
| `shared/services` | service | Translations, theme, formatter, configuration, HTTP client |
| `design-system/tokens`, `typography` | design | Design tokens and global styles, in SCSS |
| `design-system/icons`, `components`, `layouts` | design | Icons, logo, components and page layouts |
| `design-system/gallery` | feature | Every component on one page, at `/design-system` in development |
| `shared/ui` | ui | Error state, preferences menu, demonstration notice, planned page, dialog for a new secret |
| `payments` | domain | Payment types, gateways, payments table, status badge and demo data |
| `administration` | domain | What staff can read and change: types, gateways and demo data. Only the admin portal uses it |
| `authentication`, `navigation` | platform | Session, guards, sign-in pages; the shell of a portal |
| `applications` | platform | The application that the developer pages show, and its selector |
| `reporting` | feature | Dashboard and reports |
| `transactions` | feature | Transactions, payment details with their history, cancellation and refunds |
| `merchant` | feature | Applications, team, billing and settings |
| `webhooks` | feature | Address, signing secrets, event history and attempts. Used by both portals |
| `developer-tools` | feature | API keys, used by both portals; sandbox and request log |
| `operations` | feature | Staff dashboard, transactions of every merchant, reviews, webhook deliveries, providers, reconciliation, users and audit log |
| `merchant-management` | feature | Merchants, their verification, limits, members, payment methods and applications, for staff |
| `billing` | feature | Plans, subscriptions and invoices, for staff |
| `documentation` | feature | Articles and API reference, in both languages |
| `checkout-flow` | feature | The pages of `checkout`, their gateway and demo sessions. Nx does not allow it the name of the application |

A library may use its own type and those above it in this list: model, util, service, design, ui, domain, platform. Features cannot import other features. ESLint enforces this in `eslint.config.mjs`.

## Data

1. A page asks a gateway, such as `PaymentsGateway`. It never knows where the data comes from.
2. API objects (`PaymentView`) become frontend types (`Payment`) in one mapper, which refuses unknown statuses.
3. Every failure is an `ApiError` with a kind. The interface has its own text for each kind and never shows a server message.
4. The environment file of the application chooses the gateways:

| Build | Gateways |
|---|---|
| `production` | HTTP. Sandbox and production use this same build |
| `development` | HTTP. The Angular server passes `/api` on to `ALVORPAY_API_URL`, or to port 5080 |
| `testing` | Demo, without delay. The unit tests and `npm run e2e` use it |

Demo payments are generated from the merchant and the day. Totals and lists come from the same payments, so they agree. A notice on every page says that the data is invented.

The address of the API is always `/api/v1` on the page's own origin, so no build contains the name of a server. A request without an answer fails after 30 seconds.

With the real API, `GET environment` says whether payments are simulated. While they are, every page says so.

[How the portals use the API](backend-dependencies.md) lists the endpoints, and what the API does not offer.

## Developer documentation

The articles are data in `libs/documentation/src/lib/content`, and one component shows them all. They repeat [API conventions](../api/api-conventions.md) and [Merchant webhooks](../api/webhooks.md) for merchants, so change both together. Tests check that the two languages have the same structure, code and links, but not that the text matches the API. Run the code examples after changing them.

## Signing in

- The session is an `HttpOnly` cookie, so scripts cannot read it, and nothing about it is in browser storage.
- A 401 answer ends the session in the page too, and leads to the sign-in page with a way back. There is no refresh token.
- A page without the needed permission leads to `/no-access`. This only saves people from a refusal: the API checks every request again.

## Administration

The pages offer the merchant, application and review commands of `AlvorPay.Admin`, with the same rules. They leave some things out on purpose:

- **API keys.** Staff see how many keys an application has, but cannot create one, because they would see a key that belongs to the merchant.
- **Final status by hand.** A review can be closed only once its payment has a final status, as in the backend. Correcting a payment needs a second approver and is not designed.
- **Provider health.** The providers page shows results of payments. It does not say whether a provider is up, because nothing measures it.

A signed-in person is not necessarily staff. The portal says so, and the server refuses everything else.

## Checkout

- **The server decides the page.** Success, waiting and failure come from the status of the payment. An address that says otherwise is corrected, so opening `/success` proves nothing.
- **One payment.** Repeating the same request keeps its `Idempotency-Key`. When an answer is lost, the page reads the session before it offers another try. While a payment has no final result there is no way to pay again.
- **Waiting.** The page asks every 3 seconds, then every 10 and 30. It keeps the last known state when the connection drops, and stops asking once there is a result.
- **Methods.** Only those of the session appear. A card shows that it is not available: there are no card fields, and the hand-over to an acquirer waits for OD-P3 ([ADR-008](../decisions/ADR/ADR-008.md)).
- **Small.** It uses no portal library, and its pages are not lazy. A customer who loses the connection after paying must still be able to see the result.
- **Ways out.** The merchant chooses them, so only an `https` address becomes a link. The cancel address is offered until a payment may succeed, and the return address after that.

## Rules worth knowing

- A new API key or signing secret stays in the memory of one page until its dialog closes. Never store or log it.
- No portal may hold an API key to call the API. The sandbox therefore needs its own endpoint for signed-in users.
- New lists use `cursorList` and `sh-list-pagination`, and new changes use `Action`. They handle the address, repeated clicks and errors.
- A table turns into cards when its container is narrow, not when the screen is.
- The search and page of a list are in the address, so that reloading and going back keep them. A cursor leads only forward, so the address holds the cursor of every page so far.
- Amounts are integers in minor units. Formatting works on digits and never divides.
- Show the currency code, not a symbol. Dates use Mozambican time, whatever the browser says.
- Use tokens such as `var(--ap-space-4)`. Do not write colours or sizes in a component.
- Status colours mean status. Amber as a brand colour never does.
- Declare texts with `defineTranslations` and read them with `I18n.texts`.
- `PROCESSING` is not a failure. Wherever it appears, do not suggest charging again.
