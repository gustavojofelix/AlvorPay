# Hosts

Hosts start the application and wire modules together. They contain configuration, middleware and dependency registration, never business rules.

- `AlvorPay.Api` serves the HTTP API under `/api/v1`.
- `AlvorPay.Worker` submits and checks payments and refunds, sends webhooks and emails, compares statements, drafts invoices, and runs message consumers, outbox dispatch and clean-up jobs. It is separate so that slow jobs cannot affect the API. It serves HTTP only for health checks.

- `AlvorPay.Admin` is a command-line program for Alvor staff. It applies migrations, invites the first staff member, prepares demo data and helps in emergencies. Everything else is also possible through the API ([ADR-016](../../docs/decisions/ADR/ADR-016.md)).

`migrate` connects as the owner of the database. Everything else uses the application account, which cannot change tables, and refuses to work with an account that bypasses row-level security ([ADR-013](../../docs/decisions/ADR/ADR-013.md)).

Anyone with the database credentials can use the admin program. Its audit records name the operating system user, which that person could falsify, so restrict who holds those credentials.

The API never contacts RabbitMQ. It writes to the outbox, so a broker outage does not stop it.

Hosts are the only place that may reference every module.
