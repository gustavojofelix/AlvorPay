# Database standards

AlvorPay uses one PostgreSQL database. [ADR-004](../decisions/ADR/ADR-004.md) sets one schema and one EF Core `DbContext` for each module.

## Conventions

| Topic | Standard |
|---|---|
| Names | `snake_case`; plural table names |
| Primary keys | `uuid`, time-ordered (version 7) to keep index writes local |
| Timestamps | `timestamptz`, always UTC, with an `_at` suffix |
| Money | `bigint` amount in minor units beside a `char(3)` currency ([ADR-005](../decisions/ADR/ADR-005.md)) |
| Statuses | Text with a check constraint, readable in queries and safe to reorder |
| Concurrency | A version column on rows with competing writers |

## Constraints are the last line of defence

Application checks can lose a race; constraints cannot. Examples:

- amounts greater than zero
- unique application, operation and idempotency key
- unique provider and provider reference, when a reference exists
- one submission attempt for each payment
- unique provider and callback identity, once callbacks exist
- unique consumer and message ID in the inbox

A merchant reference is **not** unique within an application. One order can need several payments, for example after a failure. The idempotency key is what prevents a duplicate.

## Tenant scoping

Every merchant-owned table has `merchant_id`, and `application_id` where relevant. Indexes that serve merchant queries start with those columns. Tables in different modules are linked by ID without a foreign key; inside a module, foreign keys are required.

The migration that creates a merchant-owned table must call `EnableTenantIsolation` for it, which adds row-level security ([ADR-013](../decisions/ADR/ADR-013.md)). A test fails if a table with `merchant_id` has no policy.

## Financial history

- Never delete payments, refunds, attempts, transitions or imported statements.
- Transition and audit tables accept inserts only. A trigger refuses updates and deletes, whichever database user connects.
- Correct a mistake with a new record that refers to the original.

## Migrations

- Every schema change ships with an EF Core migration in the owning module.
- Review the generated SQL, especially locks on large tables.
- Deploy breaking changes in steps: add, migrate data, switch, then remove.
- Apply migrations as a separate deployment step with `AlvorPay.Admin migrate`. The API and worker never apply them.
- `migrate` uses the owner account (`ConnectionStrings:AlvorPayOwner`) and then sets the application account's permissions. If a new table needs deletes, or must refuse changes, add it to the lists in `ApplicationAccount`.
- Treat an applied migration as permanent. Fix it with another migration.
