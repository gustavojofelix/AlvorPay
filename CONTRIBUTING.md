# Contributing to AlvorPay

Read [CLAUDE.md](CLAUDE.md) first. It holds the engineering rules; this guide covers how to get a change merged.

## Before you write code

1. Find the work item in the [implementation tracker](docs/IMPLEMENTATION_TRACKER.md) and check that its blocking decisions are closed.
2. Read the README of each module you will touch, under [src/Modules](src/Modules/README.md).
3. Write down the acceptance criteria, database changes and security implications.
4. If the change alters an architectural decision, propose an ADR first. See [how ADRs work](docs/decisions/README.md).

## Branches and commits

- Branch from `main` and open a pull request. Do not push to `main` directly.
- Name branches `feature/…`, `fix/…`, `docs/…` or `chore/…`.
- Keep each pull request to one concern that can be reviewed in one sitting.
- Write commit subjects in the imperative: "Add payment expiry rule".

## Pull request checklist

- [ ] The build succeeds and the relevant tests pass. Include the results.
- [ ] New behaviour has tests, including failure cases.
- [ ] Input validation and authorisation are in place.
- [ ] Merchant and application scoping is enforced and tested.
- [ ] Schema changes include a migration.
- [ ] No secrets, card data or unredacted personal data appear in code, logs or fixtures.
- [ ] Public API changes are backward compatible or versioned.
- [ ] Documentation and the tracker are updated.

## Changes that need extra care

Ask for a second reviewer when a change touches:

- payment or refund state transitions
- money calculations
- idempotency, outbox or message consumers
- authentication, authorisation or tenant isolation
- provider adapters or callback handling

## Provider integrations

Use only official provider documentation or signed-off partner specifications, and link the source in the pull request. Do not infer behaviour from community SDKs. Record what you verified in [provider capabilities](docs/integrations/provider-capabilities.md).

## Secrets

Never commit credentials, including sandbox ones. Copy `.env.example` to `.env`, which Git ignores. If a secret is committed, rotate it immediately and tell the maintainers; removing it from history is not enough.
