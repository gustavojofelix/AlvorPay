# Module boundaries

The [module list](../../src/Modules/README.md) states what each module owns. This page defines how modules may interact. The split is decided in [ADR-002](../decisions/ADR/ADR-002.md).

## Rules

1. A module references another only through its `Contracts` project.
2. A module never reads or writes another module's tables, and has no foreign keys to them.
3. Domain projects never reference Infrastructure, EF Core, ASP.NET Core or messaging libraries.
4. Contracts expose DTOs and events, never entities.
5. Project references never form a cycle.
6. Only hosts reference every module.

Architecture tests enforce rules 1 and 3 to 6 through project references. For rule 2, an integration test checks that each module's context maps only its own schema. Raw SQL is not checked, so review it.

## Allowed dependencies

| Module | May use contracts from | Reason |
|---|---|---|
| Identity | Audit | Record access changes |
| Merchants | Identity, Audit | Check membership and record changes |
| Payments | Merchants, Providers, Audit | Check what an application may do, submit to a provider and record how a review was closed |
| Providers | Merchants, Audit | Find the merchant's provider configuration and record who turned a provider off |
| Webhooks | Payments, Merchants, Audit | Consume payment events and find the owning application |
| Reconciliation | Payments, Providers, Audit | Compare records and report discrepancies |
| Billing | Merchants, Audit | Name the merchant that is charged and record who changed what |
| Audit | None | Every module may depend on it, so it depends on none. Merchants supplies the names for its log |

A test compares this table with the enforced rules, so change both together. Adding a dependency is an architectural change and needs a reviewer's explicit agreement.

## Choosing how modules talk

- **Need an answer now:** call an interface in the other module's Contracts.
- **Announcing something that happened:** publish an integration event through the outbox.
- **Need another module to change its data:** ask through its contract. Never write its data directly.

Provider callbacks show the pattern. Payments receives the request and asks Providers whether it is authentic and what it means. Payments then stores it, ignores repeats and decides whether a transition is valid, all in one transaction ([ADR-018](../decisions/ADR/ADR-018.md)). Providers therefore never references Payments.

## Consistency

One transaction covers one module's data. Work that crosses modules is eventually consistent and uses the outbox. If two pieces of data must always change together, they probably belong in the same module, which is why refunds live in Payments.
