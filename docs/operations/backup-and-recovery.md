# Backup and recovery

PostgreSQL holds everything that cannot be recreated. **No backup is configured, and no restore has been tested**, because hosting is undecided (OD-T8). Both are required before production.

## What to keep

| What | How | Without it |
|---|---|---|
| PostgreSQL | Continuous archiving with point-in-time recovery, in a second location | Payments, refunds and history are lost |
| Encryption keys under `Webhooks` and `Identity` | A backup of the secrets manager, apart from the database backup | Webhooks cannot be signed, and nobody can use their authenticator app |
| RabbitMQ | No backup. Unpublished events are in PostgreSQL | Published events that were not consumed yet are lost. See below |

A backup contains personal data and needs the same protection as the database. Retention periods await legal advice (OD-R4).

Targets for how much may be lost and how long recovery may take are business decisions that nobody has made yet.

## Restoring

After a restore, AlvorPay may not know about payments that a provider collected later. **Do not let the worker run before the first three steps are done.**

1. Keep the API and worker stopped. Restore to the latest possible moment.
2. Run `migrate`, so that the application account and its permissions exist.
3. Note the moment of the restore. Ask each provider for its statements since then, because payments created after it are unknown to AlvorPay.
4. Start the worker. It continues every unfinished payment with a status query and never submits one twice.
5. Start the API.
6. Compare each affected day in reconciliation. Money without a payment appears as `UNEXPECTED`. Contact those merchants.

Merchants may repeat requests from the lost period. Their idempotency keys are lost too, so such a request would create a new payment. Tell merchants to check with their customers first.

## Losing RabbitMQ

Payments continue, because their processing does not use messages. Events wait in the outbox until the broker returns. Events that were in a queue are gone, which means missing webhooks and audit entries. To publish them again, clear `published_at` for the affected rows of the outbox tables, as the owner of the database. Consumers ignore events that they already handled.

## Restore test

Repeat every three months, and record the date, duration and result:

1. Restore the latest backup to an isolated database.
2. Run `migrate`, and start the API with a copy of the settings, without the worker.
3. Compare the number of payments and their sums for the last full day with production.
4. Delete the copy.
