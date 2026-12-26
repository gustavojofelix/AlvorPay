# Tests with the real stack

These browser tests use the four web applications with the real API, worker, PostgreSQL and RabbitMQ. Payments go to the mock provider. Nothing in them is invented by the frontend.

With `.env` in the root folder, as the [root README](../../../../../README.md#running-locally) describes:

```shell
COMPOSE="docker compose --env-file .env -f deploy/compose.yaml -f deploy/compose.test.yaml --profile app --profile web"
$COMPOSE up -d --build --wait
$COMPOSE run --rm admin invite-staff staff-1@example.com ADMINISTRATOR "Test staff"

cd src/frontend/alvorpay
STACK_STAFF_EMAIL=staff-1@example.com npm run e2e:stack
```

Every run accepts that invitation, so invite another address before the next one. `src/support/addresses.ts` lists the variables for other ports.

| File                     | Shows                                                                                             |
| ------------------------ | ------------------------------------------------------------------------------------------------- |
| `people.setup.ts`        | Invitations by email, passwords and authenticator codes for one member of staff and two merchants |
| `acceptance.spec.ts`     | One payment from the API key to its refund, in the merchant and developer portals                 |
| `administration.spec.ts` | What Alvor staff see and decide about it                                                          |
| `checkout.spec.ts`       | Payments by customers: successful, failed and without an answer                                   |
| `security.spec.ts`       | Everything that must be refused, and that no secret stays in the browser                          |

A webhook is delivered to an address that does not exist, because AlvorPay refuses private addresses. `AcceptanceTests` in `tests/AlvorPay.IntegrationTests` receives one and checks its signature.
