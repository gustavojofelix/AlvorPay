# Building blocks

Shared technical primitives with no business meaning of their own, or a meaning identical in every module.

| Project | Contains | Used by |
|---|---|---|
| `AlvorPay.BuildingBlocks.Domain` | Money, currency and results | Any layer |
| `AlvorPay.BuildingBlocks.Contracts` | Integration events, handler and outbox interfaces | Application and Contracts |
| `AlvorPay.BuildingBlocks.Infrastructure` | Outbox, inbox, RabbitMQ, PostgreSQL and background loops | Infrastructure and hosts |
| `AlvorPay.BuildingBlocks.Hosting` | Telemetry, health checks and problem details | Hosts |

For the current time, inject .NET's `TimeProvider`; there is no clock type of our own.

Add something here only when at least two modules need it. Building blocks never reference a module. Merchant, payment and provider concepts belong in their modules, however widely they are used.
