# Backend dependencies of the frontend

The portals need these before they can show real data. Nothing here is an agreed contract: names, paths and shapes are for the backend to decide.

| Need | Used by | Today | Blocked by |
|---|---|---|---|
| Sign-in, sign-out and current session for people | Every portal | None | Building [ADR-016](../decisions/ADR/ADR-016.md) |
| The merchants a user belongs to, and their roles | Merchant selector, guards | None. The Identity module is planned | ADR-016 |
| Registration and password recovery | Sign-in pages | None | ADR-016; OD-R5 for registration |
| Payments of a merchant, for a signed-in user: a list and one by ID | Recent payments, transactions, payment details | `GET /api/v1/payments` and `GET /api/v1/payments/{id}` work only with an API key and return one application's payments | ADR-016 |
| Filters for status, method and dates, and a partial reference search | Transactions | Only an exact `merchantReference`. The page offers no more than that | A decision on the contract |
| The status history of a payment | Payment details | Recorded in the database, but no endpoint returns it. The page shows only the creation and last update | A decision on the contract |
| Totals by day, status and method for a range of dates | Dashboard | None | A decision on who owns reports |
| Applications, API keys, webhooks and delivery history | Later pages | Admin commands only | ADR-016 |
| Changing the details of a user or merchant | Settings, which shows them but cannot change them | Admin commands only | ADR-016; OD-R5 for merchant details |
| Refunds | Later pages | Planned for Phase 6 | Verified provider capability |

## Questions for the backend

1. **Merchant choice.** How does a user with several merchants choose one? The portal passes a merchant ID to its gateways. The server must check membership every time, and answer 404 for another merchant.
2. **Totals.** Days must follow Mozambican time (`Africa/Maputo`), and amounts must be integers in minor units.
3. **Success rate.** The dashboard divides `SUCCEEDED` by all payments that have finished, and leaves out those in progress. Confirm that finance staff expect this.
4. **Cross-site request forgery.** Which cookie and header names?
5. **Payment methods.** Which methods may a portal offer? No provider capability is verified, so the demo names are illustrations and not a promise of availability.

## Connecting a backend

1. Write an HTTP class that extends the gateway, and a contract test for it.
2. Provide it in `apps/merchant-portal/src/environments/environment.ts` instead of the unavailable one.
3. Remove the row from this page.
