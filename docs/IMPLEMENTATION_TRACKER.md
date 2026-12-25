# Implementation tracker

**Current phase:** 1, Foundation (in review)
**Next phase:** 2, Merchants and access
**Last updated:** 25 December 2026

Phase order and entry conditions are in the [roadmap](product/scope-and-roadmap.md). Decision IDs refer to [open decisions](decisions/open-decisions.md).

Mark an item done only when it meets the Definition of Done in [CLAUDE.md](../CLAUDE.md), section 16, and link the pull request.

| Phase | Status |
|---|---|
| 0. Initialisation | Done |
| 1. Foundation | Built; repository hosting, first CI run and legal request remain |
| 2 to 10 | Not started |

## Phase 0: Initialisation

- [x] Directory structure
- [x] Product, architecture, API, database, integration and operations documents
- [x] Initial ADRs and open decisions
- [x] Root files
- [x] Project owner approved the proposed ADRs

## Phase 1: Foundation

- [x] Local Git repository with a `main` branch
- [ ] First commit, remote repository and branch protection
- [x] Solution, hosts and central package versions
- [x] Docker Compose for PostgreSQL and RabbitMQ, and local setup steps in the root README
- [x] Money type and error results; the clock is .NET's `TimeProvider`
- [x] Problem details, trace IDs, health checks and OpenTelemetry
- [x] Outbox and inbox on the RabbitMQ client, tested against a broker failure
- [x] Architecture tests for module boundaries, except table ownership
- [x] GitHub Actions workflow: build, test, dependency and secret scanning
- [ ] First successful run of the workflow on GitHub
- [ ] Legal advice requested for OD-R1

## Phase 2: Merchants and access

Needs: OD-R5 for onboarding design.

- [ ] FastEndpoints and OpenAPI, added with the first endpoint
- [ ] First migrations, and an architecture test for table ownership
- [ ] Row-level security evaluated (ADR-004)
- [ ] Merchants and applications
- [ ] API credentials: creation, hashing, rotation and revocation
- [ ] Authentication, authorisation and rate limits
- [ ] Tenant isolation, with cross-merchant tests
- [ ] Audit records for administrative actions

## Phase 3: Payment core

Needs: OD-T5 (retention), OD-T7, OD-T11.

- [ ] Payment aggregate, transitions and history
- [ ] Create, read and list endpoints
- [ ] Idempotency, including concurrent requests
- [ ] Provider contract, capabilities and mock provider
- [ ] Submission that never charges twice after a crash or redelivery
- [ ] Status checks, expiry and manual review queue
- [ ] Clean-up of old outbox and inbox rows

## Phase 4: Merchant webhooks

- [ ] Endpoint registration with address checks
- [ ] Signing and secret rotation
- [ ] Delivery, retries, attempt history and dead letters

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

Needs: OD-T9.

- [ ] Nx workspace, design tokens, themes and translations
- [ ] Sign-in and route guards
- [ ] Transactions, payment details and refunds
- [ ] Applications, credentials and webhooks
- [ ] Administration, onboarding and discrepancies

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
