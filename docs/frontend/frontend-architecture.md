# Frontend architecture

The workspace is in [src/frontend/alvorpay](../../src/frontend/alvorpay/README.md). [ADR-014](../decisions/ADR/ADR-014.md) records why it looks this way.

## Applications

| Application | Port | State |
|---|---|---|
| `merchant-portal` | 4200 | Sign-in pages, shell, dashboard, transactions, payment details, API keys, webhooks and settings. Other pages say that they are in development |
| `developer-portal` | 4201 | Documentation and API reference, open to everyone; sandbox, request log, API keys and webhooks after signing in |
| `admin-portal` | 4202 | Starting point only |
| `checkout` | 4203 | Starting point only |

## Libraries

| Library | Type | Contains |
|---|---|---|
| `shared/models`, `shared/constants` | model | Money, errors, pages, locales, storage keys |
| `shared/utilities` | util | Money, number and date formatting; calendar ranges |
| `shared/services` | service | Translations, theme, formatter, configuration, HTTP client |
| `design-system/tokens`, `typography` | design | Design tokens and global styles, in SCSS |
| `design-system/icons`, `components`, `layouts` | design | Icons, logo, components and page layouts |
| `design-system/gallery` | feature | Every component on one page, at `/design-system` in development |
| `shared/ui` | ui | Error state, preferences menu, demonstration notice, planned page, dialog for a new secret |
| `payments` | domain | Payment types, gateways, payments table, status badge and demo data |
| `authentication`, `navigation` | platform | Session, guards, sign-in pages; the shell of a portal |
| `applications` | platform | The application that the developer pages show, and its selector |
| `reporting` | feature | Dashboard |
| `transactions` | feature | Transactions and payment details; refunds are planned |
| `merchant` | feature | Settings; applications and team are planned |
| `webhooks` | feature | Address, signing secrets, event history and attempts. Used by both portals |
| `developer-tools` | feature | API keys, used by both portals; sandbox and request log |
| `documentation` | feature | Articles and API reference, in both languages |

A library may use its own type and those above it in this list: model, util, service, design, ui, domain, platform. Features cannot import other features. ESLint enforces this in `eslint.config.mjs`.

## Data

1. A page asks a gateway, such as `PaymentsGateway`. It never knows where the data comes from.
2. API objects (`PaymentDto`) become frontend types (`Payment`) in one mapper, which refuses unknown statuses.
3. Every failure is an `ApiError` with a kind. The interface has its own text for each kind and never shows a server message.
4. The environment file of the application chooses the gateways:

| Build | Gateways |
|---|---|
| `production` | Unavailable, until the backend exists |
| `development` | Demo, with a short delay |
| `testing` | Demo, without delay |

Demo payments are generated from the merchant and the day. Totals and lists come from the same payments, so they agree. A notice on every page says that the data is invented.

[Backend dependencies](backend-dependencies.md) lists what is missing.

## Developer documentation

The articles are data in `libs/documentation/src/lib/content`, and one component shows them all. They repeat [API conventions](../api/api-conventions.md) and [Merchant webhooks](../api/webhooks.md) for merchants, so change both together. Tests check that the two languages have the same structure, code and links, but not that the text matches the API. Run the code examples after changing them.

## Rules worth knowing

- A new API key or signing secret stays in the memory of one page until its dialog closes. Never store or log it.
- No portal may hold an API key to call the API. The sandbox therefore needs its own endpoint for signed-in users.
- The search and page of a list are in the address, so that reloading and going back keep them. A cursor leads only forward, so the address holds the cursor of every page so far.
- Amounts are integers in minor units. Formatting works on digits and never divides.
- Show the currency code, not a symbol. Dates use Mozambican time, whatever the browser says.
- Use tokens such as `var(--ap-space-4)`. Do not write colours or sizes in a component.
- Status colours mean status. Amber as a brand colour never does.
- Declare texts with `defineTranslations` and read them with `I18n.texts`.
- `PROCESSING` is not a failure. Wherever it appears, do not suggest charging again.
