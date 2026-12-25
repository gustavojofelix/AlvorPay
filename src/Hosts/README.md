# Hosts

Hosts start the application and wire modules together. They contain configuration, middleware and dependency registration, never business rules.

- `AlvorPay.Api` serves the HTTP API under `/api/v1`.
- `AlvorPay.Worker` runs message consumers, outbox dispatch and scheduled jobs. It is separate so that slow jobs cannot affect the API. It serves HTTP only for health checks.

The API never contacts RabbitMQ. It writes to the outbox, so a broker outage does not stop it.

Hosts are the only place that may reference every module.
