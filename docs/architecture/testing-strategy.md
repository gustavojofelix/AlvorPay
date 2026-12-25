# Testing strategy

Tests concentrate on the places where a defect loses money, charges twice or exposes another merchant's data.

| Type | Proves | Tools |
|---|---|---|
| Domain | Transitions, money and refund limits | xUnit |
| Application | Use-case behaviour and authorisation | xUnit |
| Architecture | Module and layer rules | xUnit over project files |
| Database | Mappings, constraints, concurrency and scoping | Testcontainers with PostgreSQL |
| API | HTTP contract, authentication, errors and idempotency | ASP.NET Core test host; Testcontainers when data is involved |
| Provider contract | Every adapter honours the shared contract | Recorded or simulated official responses |
| Frontend | Components, state and forms | Vitest, through the Angular test builder |
| End to end | Critical journeys and accessibility, with demo data until portals have a backend | Playwright and axe |

Use real PostgreSQL for database behaviour. An in-memory substitute does not reproduce its constraints, locking or concurrency.

## Scenarios that must be covered

**Duplicates and concurrency**
- The same idempotency key sent twice, both one after the other and at the same time
- The same key sent with a different body
- A duplicate callback, and two workers handling one payment
- Concurrent refunds that together exceed the payment

**Uncertain outcomes**
- A timeout before and after the provider receives the request
- A crash between submission and saving the result
- A success reported after a final status

**Invalid input and access**
- Zero, negative and over-precise amounts, and a currency mismatch
- Forged, malformed and replayed callbacks
- Invalid state transitions
- Cross-merchant and cross-application access on every resource

## Mock provider

`MockPaymentProvider` can produce success, failure, lost requests and answers, wrong amounts and unknown outcomes on request. Callbacks are added with the first provider that uses them. It is unavailable in production, and a test proves that.

## Provider sandboxes

Sandbox tests run separately from pull-request checks because they depend on external systems. A sandbox pass does not verify a production capability.
