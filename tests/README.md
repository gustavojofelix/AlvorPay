# Cross-module tests

Module tests sit beside their module as `src/Modules/<Module>/AlvorPay.Modules.<Module>.Tests`. This folder is for tests that span modules:

| Project | Covers | Needs Docker |
|---|---|---|
| `AlvorPay.ArchitectureTests` | Dependency and layering rules | No |
| `AlvorPay.BuildingBlocks.Tests` | Money and results | No |
| `AlvorPay.HostTests` | Start-up, health checks and error responses of both hosts | No |
| `AlvorPay.IntegrationTests` | Messaging, API access, tenant isolation, administration and audit against real PostgreSQL and RabbitMQ | Yes |

Phase 3 adds `AlvorPay.ProviderContractTests` and `AlvorPay.EndToEndTests`. Each integration test uses its own database and broker virtual host, so tests run in parallel safely.
 See the [testing strategy](../docs/architecture/testing-strategy.md).
