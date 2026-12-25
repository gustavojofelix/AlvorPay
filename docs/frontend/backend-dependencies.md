# Backend dependencies of the frontend

The applications need these before they can show real data. Nothing here is an agreed contract: names, paths and shapes are for the backend to decide.

| Need | Used by | Today | Blocked by |
|---|---|---|---|
| Sign-in, sign-out and current session for people | Every portal | None | Building [ADR-016](../decisions/ADR/ADR-016.md) |
| The merchants a user belongs to, and their roles | Merchant selector, guards | None. The Identity module is planned | ADR-016 |
| Registration and password recovery | Sign-in pages | None | ADR-016; OD-R5 for registration |
| Payments of a merchant, for a signed-in user: a list and one by ID | Recent payments, transactions, payment details | `GET /api/v1/payments` and `GET /api/v1/payments/{id}` work only with an API key and return one application's payments | ADR-016 |
| Filters for status, method and dates, and a partial reference search | Transactions | Only an exact `merchantReference`. The page offers no more than that | A decision on the contract |
| The status history of a payment | Payment details | Recorded in the database, but no endpoint returns it. The page shows only the creation and last update | A decision on the contract |
| Totals by day, status and method for a range of dates | Dashboard | None | A decision on who owns reports |
| Applications of a merchant | Application selector | Admin commands only | ADR-016 |
| API keys: list, create and revoke | API keys | Admin commands only | ADR-016 |
| Webhooks: read, register and remove the address; add and revoke secrets | Webhooks | Admin commands only | ADR-016 |
| Webhook deliveries: a list with a status filter, one with its attempts, and sending again | Webhooks | Recorded in the database. Admin commands list and resend only the ones that were given up | ADR-016 |
| Test payments for a signed-in user, in the sandbox only: create, read and list, with the full request and response | Sandbox | `/api/v1/payments` needs an API key, which must not reach a browser | ADR-016; a decision on the contract |
| A log of API requests by application | Request log | None. Requests are traced for operations, not stored for merchants | A decision on whether to build it, and on masking and retention |
| Changing the details of a user or merchant | Settings, which shows them but cannot change them | Admin commands only | ADR-016; OD-R5 for merchant details |
| Knowing that a signed-in person is Alvor staff, and refusing everyone else | Admin portal | None. ADR-016 describes merchant users only | ADR-016; a decision on staff roles |
| Merchants: a list with name and status filters, one by ID; register, suspend, reactivate, enable and disable a payment method | Merchants | Admin commands make the changes. Nothing lists merchants | Staff sign-in |
| Applications of every merchant, with the number of active keys; registering one | Applications | An admin command registers one. Nothing lists them | Staff sign-in |
| Payments of every merchant, with the merchant's name, and filters for merchant, status and exact reference; one by ID with its reviews | Staff transactions | None | Staff sign-in; a decision on the contract |
| Open reviews, oldest first, and closing one | Reviews | Admin commands do both | Staff sign-in |
| Counts for the last seven days: payments by status, open reviews, webhooks given up, merchants by status | Staff dashboard | None. Some are measured for operations | A decision on who owns reports |
| The provider of each payment method, whether it answers status queries, and the results of its payments | Providers | Known inside the Providers module only | A decision on the contract |
| Audit entries, newest first, with a merchant filter and the merchant's name | Audit log | Recorded in the database, but nothing reads them | Staff sign-in |
| Reconciliation | Planned page | Planned for Phase 7 | Provider statement access |
| Billing | Planned page | None. Nothing says what AlvorPay charges | A business decision |
| Staff and merchant users | Planned page | None | ADR-016 |
| Checkout sessions: a merchant's server creates one with an API key; a customer's browser reads it and pays it without a key | Checkout | None. `POST /api/v1/payments` needs an API key, which must not reach a browser | A decision on the contract, and an ADR |
| Card payment on the page of an acquirer, and the way back | Checkout | None. No acquirer is selected | OD-P3 |
| Refunds | Later pages | Planned for Phase 6 | Verified provider capability |

## Questions for the backend

1. **Merchant choice.** How does a user with several merchants choose one? The portal passes a merchant ID to its gateways. The server must check membership every time, and answer 404 for another merchant.
2. **Totals.** Days must follow Mozambican time (`Africa/Maputo`), and amounts must be integers in minor units.
3. **Success rate.** The dashboard divides `SUCCEEDED` by all payments that have finished, and leaves out those in progress. Confirm that finance staff expect this.
4. **Cross-site request forgery.** Which cookie and header names?
5. **Payment methods.** Which methods may a portal offer? No provider capability is verified, so the demo names are illustrations and not a promise of availability.
6. **Sandbox results.** The page offers the phone endings of `MockPaymentProvider` (000, 001, 002, 005 and 007). Will the public sandbox keep them, or use provider sandboxes?
7. **Base address.** The documentation uses the variable `ALVORPAY_URL`, because no public address is decided.
8. **Second approver.** The security design asks for one on sensitive actions. Does that include suspending a merchant or enabling a payment method? The admin commands need only one person, and so do the pages.
9. **Who acted.** The audit log stores the computer's user name today. What will it store for someone in the portal?

## What checkout sessions must guarantee

The pages rely on these. Without them a customer could be charged twice or misled.

1. A session has at most one payment without a final result. A second one is refused, even with another key or phone number.
2. Repeating a request with the same `Idempotency-Key` returns the same payment.
3. The merchant's server sets the amount, currency, methods and return address. The browser cannot change them.
4. The session lists only methods that the merchant has enabled and a provider handles.
5. The ID cannot be guessed, the session expires, and reading and paying have rate limits. Paying sends a request to a phone, so it can be used to annoy someone.
6. The answer leaves out the customer's phone number and anything else about the merchant, because anyone with the address can read it.
7. The session can still be read for some time after it ends, because a result can take hours.

Open questions: may a failed payment be followed by another in the same session, with the same merchant reference? How long does a session live? Do merchants need to approve return addresses in advance?

## Connecting a backend

1. Write an HTTP class that extends the gateway, and a contract test for it.
2. Provide it in `src/environments/environment.ts` of each application that uses it, instead of the unavailable one.
3. Remove the row from this page.
