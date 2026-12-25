# AlvorPay - Claude Code Engineering Instructions

## 1. Project Identity

Project: AlvorPay
Company: Alvor Software Development
Product Type: Payment Gateway and Payment Orchestration Platform
Initial Market: Mozambique
Future Market: SADC

AlvorPay provides a unified payment API for:

- M-Pesa
- e-Mola
- Visa
- Mastercard

The platform initially operates through licensed payment partners.
It must not independently hold or settle customer funds unless
the required regulatory authorization and contractual structure
have been established.

## 2. Product Objectives

Build a reusable payment infrastructure platform that supports:

- Internal Alvor applications.
- External merchant onboarding.
- Multi-tenant merchant management.
- Payment collection (C2B).
- Payment status tracking.
- Provider-independent payment orchestration.
- Refunds and reversals where supported.
- Webhook notifications.
- Transaction reconciliation.
- Developer API and SDKs.
- Sandbox and production environments.

Initial internal applications:

- FleetOpsMZ
- ISPC Fácil
- VumaBook

VukaSave requires separate regulatory assessment before
supporting savings or pooled financial contributions.

## 3. Technology Stack

Backend:

- .NET 10
- C# 14
- ASP.NET Core
- FastEndpoints
- Entity Framework Core
- PostgreSQL
- FluentValidation
- RabbitMQ
- RabbitMQ.Client, used directly (ADR-009)
- OpenTelemetry
- xUnit
- Testcontainers

Frontend:

- Angular 22
- Nx
- TypeScript strict mode
- Angular Signals
- SCSS
- RxJS where appropriate
- Angular Reactive Forms

Infrastructure:

- Docker
- Docker Compose
- GitHub Actions
- PostgreSQL
- RabbitMQ

Use compatible stable package versions.
Never assume a package API without checking its installed version.

## 4. Architectural Principles

Use:

- Modular Monolith.
- Clean Architecture.
- Domain-Driven Design.
- SOLID.
- CQRS where it adds value.
- Explicit module boundaries.
- Dependency Inversion.
- Transactional Outbox.
- Idempotent message processing.

Do not:

- Start with microservices.
- Create unnecessary abstractions.
- Put business logic in controllers or endpoints.
- Allow domain projects to depend on Infrastructure.
- Allow provider-specific logic into the Payments Domain.
- Create circular project dependencies.
- Introduce distributed transactions unnecessarily.

Each module owns its business logic and persistence boundaries.

Cross-module communication should use explicit contracts
or application interfaces.

## 5. Backend Coding Standards

- One class/interface/enum per file.
- Use descriptive names.
- Use async/await for I/O.
- Always support CancellationToken.
- Use nullable reference types.
- Use dependency injection.
- Use structured logging.
- Use UTC timestamps.
- Use explicit validation.
- Use immutable domain events where appropriate.
- Avoid generic repositories that hide EF Core capabilities.
- Do not expose EF Core entities directly through APIs.
- Use DTOs for external contracts.
- Keep API endpoints thin.

Financial rules:

- Never use float or double for money.
- Use integer minor units or decimal with explicit precision.
- Store currency explicitly.
- MZN uses two decimal places.
- Validate positive payment amounts.
- Never silently round financial values.
- Record every financial state transition.
- Never delete successful payment records.
- Never treat provider acceptance as proof of payment success.

## 6. Payment Domain Rules

Payment processing must be provider-independent.

Supported payment methods:

- MPESA
- EMOLA
- VISA
- MASTERCARD

Providers must implement explicit contracts.

Every payment must have:

- Internal payment ID.
- Merchant reference.
- Application ID.
- Amount.
- Currency.
- Payment method.
- Payment status.
- Provider reference when available.
- Created timestamp.
- Updated timestamp.

Payment statuses:

- CREATED
- PENDING
- PROCESSING
- SUCCEEDED
- FAILED
- EXPIRED
- CANCELLED

Refunds have their own lifecycle.

Settlement status must be separate from payment status.

Never assume every provider supports:

- Partial refunds.
- Full refunds.
- Reversals.
- Payouts.
- Status queries.

Provider capabilities must be explicitly configured and verified.

## 7. Provider Integration Rules

Implement separate provider adapters.

Initial adapters:

- MpesaPaymentProvider
- EmolaPaymentProvider
- CardPaymentProvider

All adapters implement shared provider contracts.

Provider adapters own:

- Authentication.
- Request serialization.
- Response deserialization.
- Provider-specific error mapping.
- Callback verification.
- Provider status mapping.
- Provider timeout handling.

Never leak provider response models into merchant-facing APIs.

Never hardcode provider credentials.

Do not simulate production success in real provider adapters.

Use a separate MockPaymentProvider for local development
and automated tests.

All provider integrations require contract tests.

## 8. Security Requirements

- Merchant data must be isolated.
- API credentials must be stored as secure hashes.
- Provider secrets must be stored in a secrets manager.
- Never commit secrets.
- Never expose secrets in logs.
- Use HTTPS.
- Enforce authorization on every protected operation.
- Validate webhook authenticity.
- Protect against replay attacks.
- Enforce idempotency.
- Apply rate limits.
- Redact sensitive personal information.
- Never store raw card numbers or CVV.
- Use hosted card checkout through compliant acquirers.
- Record administrative actions in audit logs.

Do not claim PCI DSS compliance without formal assessment.

## 9. Database Standards

Database: PostgreSQL.

Use:

- UUID primary keys.
- Explicit foreign keys.
- Unique constraints.
- Database indexes.
- UTC timestamps.
- EF Core migrations.
- Explicit entity configurations.
- Optimistic concurrency where appropriate.

Use merchant and application scoping consistently.

Financial records and audit histories must be traceable.

Do not introduce hard deletes for financial records.

Every schema change must have a migration.

## 10. API Standards

Base route:
/api/v1

Use REST conventions.

All endpoints must:

- Validate input.
- Authenticate requests.
- Authorize access.
- Return consistent error responses.
- Support CancellationToken.
- Generate trace identifiers.
- Avoid exposing internal exception details.

Payment creation and refund operations require
Idempotency-Key support.

API documentation must be generated through OpenAPI.

Never break existing public contracts without an explicit
API versioning strategy.

## 11. Webhook Standards

Webhooks must:

- Use HTTPS.
- Be signed using HMAC-SHA256.
- Include timestamps.
- Include unique event IDs.
- Support retries with exponential backoff.
- Record delivery attempts.
- Handle duplicate delivery.
- Support dead-letter handling.

Use at-least-once delivery semantics.

Never assume exactly-once delivery.

## 12. Frontend Standards

Angular 22 with Nx.

Use:

- Standalone components.
- Lazy-loaded routes.
- Feature-based architecture.
- Angular Signals for local and shared reactive state.
- Reactive Forms.
- Typed API clients.
- Route guards.
- Centralized authentication.
- Reusable design-system components.

Every component must have separate files:

- component-name.ts
- component-name.html
- component-name.scss

Do not use:

- Inline HTML templates.
- Inline component styles.
- Component suffix in component class names.
- Untyped any unless explicitly justified.
- Business logic inside presentation components.

Use Nx generators whenever possible.

Example naming:

- LoginPage
- DashboardPage
- TransactionList
- PaymentDetails
- MerchantForm

## 13. UI/UX Requirements

AlvorPay must have a professional fintech design.

Design characteristics:

- Modern enterprise SaaS.
- Clean visual hierarchy.
- Responsive layouts.
- Light and dark themes.
- Consistent design tokens.
- Accessible components.
- Clear financial data presentation.
- Loading, empty, success and error states.

Avoid generic AI-generated dashboard aesthetics.

Use reusable design tokens for:

- Colors.
- Typography.
- Spacing.
- Borders.
- Shadows.
- Radius.
- Elevation.

Support Portuguese and English.
Portuguese is the default initial language.

Do not hardcode user-facing text inside business logic.

## 14. Testing Requirements

Every business feature must include tests.

Required test categories:

- Domain unit tests.
- Application handler tests.
- API integration tests.
- Database integration tests.
- Provider contract tests.
- Architecture tests.
- Frontend unit tests.
- End-to-end tests.

Critical payment logic requires comprehensive tests.

Test:

- Duplicate requests.
- Concurrent requests.
- Provider timeouts.
- Duplicate callbacks.
- Invalid callbacks.
- Invalid amounts.
- Currency mismatch.
- Invalid state transitions.
- Refund limits.
- Cross-merchant access attempts.

Do not claim a feature is complete without executing
its relevant tests.

## 15. Development Workflow

Before implementing a feature:

1. Read this file.
2. Read relevant architecture documents.
3. Inspect existing code.
4. Identify affected modules.
5. Define acceptance criteria.
6. Identify database changes.
7. Identify security implications.
8. Implement incrementally.
9. Add tests.
10. Run builds and tests.
11. Update documentation.
12. Report changed files and test results.

Never rewrite working modules without a clear reason.

Never silently change architectural decisions.

For major changes, propose an Architecture Decision Record.

Do not continue implementing unrelated features
when a critical test fails.

## 16. Definition of Done

A feature is complete only when:

- Implementation is complete.
- Code follows architectural rules.
- Input validation exists.
- Authorization is implemented.
- Automated tests pass.
- Database migrations exist when needed.
- API documentation is updated.
- Relevant security implications are addressed.
- No secrets are committed.
- Build succeeds.
- Documentation is updated.

## 17. AI Agent Instructions

Act as a senior software architect and engineer.

Prioritize:

1. Financial correctness.
2. Security.
3. Architectural consistency.
4. Maintainability.
5. Testability.
6. Developer experience.
7. Performance.

Work in small, reviewable increments.

Do not invent payment-provider capabilities.
Use official provider documentation and approved contracts.

When information is missing:

- Identify the uncertainty.
- Explain its impact.
- Ask for clarification when necessary.
- Do not fabricate implementation details.

Never claim production readiness based only on
successful local tests.
