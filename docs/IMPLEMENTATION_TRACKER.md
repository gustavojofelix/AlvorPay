# Implementation tracker

**Current phase:** none in progress
**Next phase:** 5, M-Pesa sandbox, blocked by OD-P1, OD-P4 and OD-P5
**Last updated:** 25 December 2026

Phase order and entry conditions are in the [roadmap](product/scope-and-roadmap.md). Decision IDs refer to [open decisions](decisions/open-decisions.md).

Mark an item done only when it meets the Definition of Done in [CLAUDE.md](../CLAUDE.md), section 16, and link the pull request.

| Phase | Status |
|---|---|
| 0. Initialisation | Done |
| 1. Foundation | Built; repository hosting, first CI run and legal request remain |
| 2. Merchants and access | Built except onboarding |
| 3. Payment core | Done, with the mock provider |
| 4. Merchant webhooks | Done |
| 5 to 7 | Not started |
| 8. Portal | Frontend started with demo data; no backend yet |
| 9 and 10 | Not started |

## Phase 0: Initialisation

- [x] Directory structure
- [x] Product, architecture, API, database, integration and operations documents
- [x] Initial ADRs and open decisions
- [x] Root files
- [x] Project owner approved the proposed ADRs

## Phase 1: Foundation

- [x] Local Git repository with a `main` branch
- [x] First commit
- [ ] Remote repository and branch protection
- [x] Solution, hosts and central package versions
- [x] Docker Compose for PostgreSQL and RabbitMQ, and local setup steps in the root README
- [x] Money type and error results; the clock is .NET's `TimeProvider`
- [x] Problem details, trace IDs, health checks and OpenTelemetry
- [x] Outbox and inbox on the RabbitMQ client, tested against a broker failure
- [x] Architecture tests for module boundaries
- [x] GitHub Actions workflow: build, test, dependency and secret scanning
- [ ] First successful run of the workflow on GitHub
- [ ] Legal advice requested for OD-R1

## Phase 2: Merchants and access

Needs: OD-R5 for onboarding design.

- [x] FastEndpoints and OpenAPI, with the first endpoint
- [x] First migrations, and a test for table ownership
- [x] Merchants and applications, managed by command until the portal exists
- [x] API credentials: creation, hashing, rotation and revocation
- [x] Authentication and rate limits
- [x] Tenant isolation in EF Core, with cross-merchant tests
- [x] Audit records for administrative actions
- [x] ADR-010 (API keys) approved by the project owner
- [x] Row-level security, with separate database accounts for migrations and the application
- [x] ADR-013 (database accounts and row-level security) approved by the project owner
- [ ] Onboarding data and approval steps, after OD-R5

## Phase 3: Payment core

- [x] Payment aggregate, transitions and history
- [x] Create, read and list endpoints, with validation errors in the documented format
- [x] Suspended merchants refused when starting payments
- [x] Idempotency, including concurrent requests
- [x] Provider contract, capabilities and mock provider
- [x] Submission that never charges twice after a crash or redelivery
- [x] Status checks, expiry and manual review queue
- [x] Clean-up of old outbox and inbox rows
- [x] ADR-011 (payment work driven by the database) approved by the project owner
- [x] Payment methods enabled for each merchant
- [x] Closing a review, with an audit record. Only possible once the payment has a final status

## Phase 4: Merchant webhooks

- [x] Payment events published by Payments
- [x] Endpoint registration with address checks
- [x] Signing and secret rotation
- [x] Delivery, retries, attempt history and dead letters
- [x] ADR-012 (webhook delivery, secrets and address checks) approved by the project owner

## Phase 5: M-Pesa sandbox

Needs: OD-P1, OD-P4, OD-P5, and OD-T8 for callbacks.

- [ ] Capabilities recorded from the official specification
- [ ] Adapter, error mapping and contract tests
- [ ] Callback endpoint and verification
- [ ] Sandbox journey run and recorded

## Phase 6: Refunds

Needs: a provider with a verified refund or reversal capability.

- [ ] Refund lifecycle and limits, including concurrent requests
- [ ] Refund endpoints with idempotency
- [ ] Refund webhooks

## Phase 7: Reconciliation

Needs: provider statement access.

- [ ] Statement import that is safe to repeat
- [ ] Matching and discrepancy handling
- [ ] Settlement status

## Phase 8: Portal

Sign-in is decided in [ADR-016](decisions/ADR/ADR-016.md). Frontend work started early with invented data. [Backend dependencies](frontend/backend-dependencies.md) lists what each part waits for.

- [x] Nx workspace, design tokens, themes and translations
- [x] ADR-014 (frontend workspace) and ADR-015 (portal sessions) approved by the project owner
- [ ] Sign-in and route guards. The pages and guards exist with a demo adapter; real sign-in waits for the items below
- [ ] Rules of ADR-016 approved by the project owner
- [ ] Identity module: users, memberships, invitations and audit records
- [ ] Sign-in with a second factor, server sessions and password recovery. Needs an email service
- [ ] Portal endpoints that check membership, with cross-merchant tests
- [ ] Second-factor pages in the portal, connected to the real endpoints
- [ ] Merchant dashboard. The page exists with demo data; totals need an endpoint
- [ ] Transactions and payment details. The pages exist with demo data; they need a payments endpoint for signed-in users
- [x] Settings for language and theme
- [ ] Account and merchant details in the settings. Shown read-only with demo data; real data and changes need endpoints
- [ ] Refunds
- [x] Developer documentation and API reference in the developer portal
- [ ] API keys and webhooks, including sending a dead delivery again. The pages exist in both portals with demo data; they need endpoints
- [ ] Sandbox and request log. The pages exist with demo data; the backend has neither
- [ ] Applications: creating and renaming them
- [ ] Correcting a payment that stays unresolved, with a second approver
- [ ] Administration: dashboard, merchants, applications, transactions, reviews, providers and audit log. The pages exist with demo data; they need endpoints and staff sign-in
- [ ] Checkout: method selection, waiting, success and failure. The pages exist with demo data; the backend has no checkout sessions
- [ ] Users, billing, onboarding and discrepancies

## Phase 9: e-Mola and cards

Needs: OD-P2, OD-P3, OD-R6.

- [ ] e-Mola adapter and contract tests
- [ ] Hosted card checkout adapter and contract tests

## Phase 10: Production readiness

Needs: OD-R1, OD-R2, OD-R4, OD-R5, OD-T8, and the [production gate](product/scope-and-roadmap.md#production-gate).

- [ ] Hosting, secrets manager, monitoring and runbooks
- [ ] Security review and penetration test
- [ ] Restore test and load test
- [ ] Pilot with one internal application
