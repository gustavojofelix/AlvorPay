# Repository initialisation report

**Date:** 25 December 2026
**Scope:** structure, documentation and configuration. No application code.

## Result

The repository is ready for review. Phase 1 can start once the project owner settles OD-T1, OD-T3, OD-T6 (schemas) and OD-T10 in [open decisions](../decisions/open-decisions.md).

## Findings that need attention

1. **AlvorPay may need its own authorisation.** Mozambican law defines payment aggregators as a regulated category, in terms close to AlvorPay's model. Working through licensed partners may not be enough. Get legal advice early (OD-R1, [details](../product/regulatory-considerations.md)).
2. **MassTransit needs a licensing decision.** Version 9 is commercial, and maintenance of version 8 is only announced through at least the end of 2026 (OD-T1, [ADR-009](../decisions/ADR/ADR-009.md)).
3. **Angular 21 is no longer the active version.** It receives critical and security fixes only, until June 2027 (OD-T2).
4. **M-Pesa callbacks limit hosting.** They need a public port from 11000 to 19000, and the public documentation does not explain how to authenticate them (OD-P4, OD-T8).
5. **No public e-Mola merchant API documentation was found**, and no card acquirer is selected (OD-P2, OD-P3).

## Files

| Area | Files |
|---|---|
| Root | `README.md`, `CONTRIBUTING.md`, `.editorconfig`, `.gitignore`, `.env.example` |
| Product | Overview, scope and roadmap, regulatory considerations, glossary |
| Architecture | Overview, repository structure, module boundaries, payment lifecycle, messaging and idempotency, security, testing strategy |
| API and database | API conventions, webhooks, database standards |
| Integrations and operations | Provider contract, provider capabilities, environments |
| Decisions | ADR-002 to ADR-009, ADR index, open decisions |
| Progress | Documentation index, implementation tracker, this report |
| Code areas | READMEs for `src`, its hosts, building blocks and seven modules, `tests`, `frontend` and `deploy` |

`README.md` and `CONTRIBUTING.md` existed but were empty. `CLAUDE.md` and `ADR-001.md` were not changed.

## Choices made

- **Project folders were not created.** Structure stops at module level. .NET and Nx generators will create the projects, which avoids empty placeholders. [Repository structure](../architecture/repository-structure.md) lists the names.
- **New design choices are marked Proposed.** Only rules already in CLAUDE.md were recorded as Accepted.
- **The module list is a proposal.** CLAUDE.md does not name the modules, so ADR-002 needs approval.

## Checks

| Check | Result |
|---|---|
| Expected folders exist, and no folder or file is empty | Passed |
| Internal documentation links and anchors resolve | Passed |
| Every decision and ADR reference exists | Passed |
| Every document is linked from another | Passed |
| `.gitignore` tested with sample paths | Passed, after correcting the Nx cache rule |
| `.editorconfig` tested with `dotnet format` on a temporary project | Passed |
| Application build and tests | Not applicable; there is no code |

Mermaid diagrams were not rendered. The regulatory sources were read as text and have not been reviewed by counsel.

## Outstanding

- 22 open decisions: 6 regulatory, 5 provider and 11 technical
- Five proposed ADRs: 002, 004, 005, 007 and 009
- The folder is not yet a Git repository; creating it is the first Phase 1 item
