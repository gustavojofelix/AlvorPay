# Repository structure

```text
AlvorPay/
  src/
    Hosts/              Executables
    BuildingBlocks/     Shared technical primitives
    Modules/
      Identity/  Merchants/  Payments/  Providers/
      Webhooks/  Reconciliation/  Billing/  Audit/
    frontend/alvorpay/  Nx workspace
  tests/                Tests that span modules
  deploy/               Containers and environment configuration
  docs/
    product/  architecture/  api/  database/
    integrations/  operations/  reports/  frontend/
    decisions/ADR/
```

Each code area has a README that states what belongs there. Module projects are created only when they have content. [Frontend architecture](../frontend/frontend-architecture.md) describes the Nx workspace.

## Backend project names

A full module uses these projects:

| Project | Contains | May reference |
|---|---|---|
| `AlvorPay.Modules.<Module>.Domain` | Entities, value objects, domain rules and events | Domain-safe building blocks |
| `AlvorPay.Modules.<Module>.Application` | Use cases, validation and ports | Its Domain and Contracts; other modules' Contracts |
| `AlvorPay.Modules.<Module>.Infrastructure` | EF Core, messaging and external clients | Its Application, Domain and Contracts |
| `AlvorPay.Modules.<Module>.Contracts` | Interfaces, DTOs and integration events for other modules | Contract-safe building blocks |
| `AlvorPay.Modules.<Module>.Tests` | Unit and handler tests | Its own module |

Create a project only when it has content. Audit, for example, may not need a separate Domain project.

Module endpoints live in the module's Infrastructure project unless Phase 2 shows that a separate project is clearer. They stay thin and call the Application layer.

## Documentation

- Keep a module's responsibilities in its README and system-wide rules in `docs/`.
- Link to a fact instead of repeating it.
- Put decisions in ADRs, not in guides.
