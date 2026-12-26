# Architecture decisions

An Architecture Decision Record (ADR) captures one significant decision, its context and its consequences.

| ADR | Decision | Status |
|---|---|---|
| [ADR-001](ADR/ADR-001.md) | Modular monolith | Accepted |
| [ADR-002](ADR/ADR-002.md) | Module catalogue and layering | Accepted |
| [ADR-003](ADR/ADR-003.md) | Provider-independent payments with explicit capabilities | Accepted |
| [ADR-004](ADR/ADR-004.md) | One schema per module and layered tenant isolation | Accepted |
| [ADR-005](ADR/ADR-005.md) | Money as integer minor units | Accepted |
| [ADR-006](ADR/ADR-006.md) | Transactional outbox and at-least-once delivery | Accepted |
| [ADR-007](ADR/ADR-007.md) | Idempotency key behaviour | Accepted |
| [ADR-008](ADR/ADR-008.md) | Hosted card checkout | Accepted |
| [ADR-009](ADR/ADR-009.md) | RabbitMQ client used directly | Accepted |
| [ADR-010](ADR/ADR-010.md) | API key format and verification | Accepted |
| [ADR-011](ADR/ADR-011.md) | Payment work driven by the database | Accepted |
| [ADR-012](ADR/ADR-012.md) | Webhook delivery, secrets and address checks | Accepted |
| [ADR-013](ADR/ADR-013.md) | Separate database accounts and row-level security | Accepted |
| [ADR-014](ADR/ADR-014.md) | Frontend workspace | Accepted |
| [ADR-015](ADR/ADR-015.md) | Portal sessions | Accepted |
| [ADR-016](ADR/ADR-016.md) | Sign-in for portal users | Product accepted; rules proposed |
| [ADR-017](ADR/ADR-017.md) | Billing module and portal access across modules | Proposed |
| [ADR-018](ADR/ADR-018.md) | Provider callbacks applied by Payments | Proposed |
| [ADR-019](ADR/ADR-019.md) | Pausing webhooks and changing their address | Proposed |

ADRs 003, 006 and 008 record rules already set in [CLAUDE.md](../../CLAUDE.md). The project owner approved 002, 004, 005, 007, 009, 010, 011, 012, 013, 014 and 015 on 25 December 2026. ADRs 017, 018, 019 and the rules in 016 are built, and still wait for that approval.

## When to write one

Write an ADR when a choice is costly to reverse, affects several modules or departs from CLAUDE.md. Questions that are not ready for an ADR go in [open decisions](open-decisions.md).

## Process

1. Copy the headings from an existing ADR and take the next number.
2. Submit it as Proposed, with real alternatives and their costs.
3. The project owner accepts or rejects it.
4. Update this index and close any related open decision.

Do not rewrite an accepted ADR. Replace it with a new one, and mark the old one "Superseded by ADR-NNN".
