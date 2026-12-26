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
| Browser, demo data | Every page of each application, on a desktop and a phone, with accessibility | Playwright and axe: `npm run e2e` |
| Browser, real stack | Signing in, one payment through every application, checkout, and access that must be refused | Playwright with the API, worker, PostgreSQL and RabbitMQ: `npm run e2e:stack` |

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

`MockPaymentProvider` produces [every situation](../integrations/mock-provider.md) on request, including repeated and forged callbacks, refunds and faulty statements. It is unavailable in production, and a test proves that.

## Provider sandboxes

Sandbox tests run separately from pull-request checks because they depend on external systems. A sandbox pass does not verify a production capability.
