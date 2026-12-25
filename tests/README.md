# Cross-module tests

Module tests sit beside their module as `src/Modules/<Module>/AlvorPay.Modules.<Module>.Tests`. This folder is for tests that span modules:

| Project | Covers | Needs Docker |
|---|---|---|
| `AlvorPay.ArchitectureTests` | Dependency and layering rules | No |
| `AlvorPay.BuildingBlocks.Tests` | Money and results | No |
| `AlvorPay.HostTests` | Start-up, health checks and error responses of both hosts | No |
| `AlvorPay.ProviderContractTests` | What every provider adapter must do, and routing | No |
| `AlvorPay.IntegrationTests` | Messaging, API access, tenant isolation, database permissions, administration, audit, payments with the mock provider and webhooks, against real PostgreSQL and RabbitMQ | Yes |

To add a provider adapter, inherit `PaymentProviderContract` and prepare its situations.

Each integration test uses its own database and broker virtual host, so tests run in parallel safely. See the [testing strategy](../docs/architecture/testing-strategy.md).
