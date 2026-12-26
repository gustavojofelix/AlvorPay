# AlvorPay

AlvorPay is a payment gateway and orchestration platform by Alvor Software Development. It gives applications one API for collecting payments through M-Pesa, e-Mola, Visa and Mastercard, starting in Mozambique.

> **Status: the backend works with a mock provider only.** Nothing here can collect real money. See the [implementation tracker](docs/IMPLEMENTATION_TRACKER.md).

AlvorPay connects merchants to licensed payment partners. It must not hold or settle customer funds unless the required authorisation and contracts are in place. Whether the platform itself needs authorisation is an [open decision](docs/decisions/open-decisions.md) that blocks production use.

## Where to start

| You want to | Read |
|---|---|
| Understand the product | [Product overview](docs/product/product-overview.md) |
| Understand the system | [Architecture overview](docs/architecture/overview.md) |
| Find where code belongs | [Repository structure](docs/architecture/repository-structure.md) |
| Contribute a change | [CONTRIBUTING.md](CONTRIBUTING.md) |
| See what is undecided | [Open decisions](docs/decisions/open-decisions.md) |
| Browse everything | [Documentation index](docs/README.md) |

[CLAUDE.md](CLAUDE.md) holds the binding engineering rules. If another document disagrees with it, CLAUDE.md wins and the other document needs fixing.

## Technology

- **Backend:** .NET 10, ASP.NET Core, FastEndpoints, EF Core, PostgreSQL, RabbitMQ
- **Frontend:** Angular 22 with Nx, TypeScript strict mode
- **Operations:** Docker, GitHub Actions, OpenTelemetry

## Layout

| Folder | Contents |
|---|---|
| [src](src/README.md) | Backend: hosts, building blocks and modules |
| [src/frontend/alvorpay](src/frontend/alvorpay/README.md) | Angular and Nx workspace |
| [tests](tests/README.md) | Tests that span modules |
| [deploy](deploy/README.md) | Container and environment definitions |
| [docs](docs/README.md) | Product, architecture, API, operations and decisions |

## Running locally

### With one command

On Windows with Docker Desktop, this starts everything in containers, with a demo merchant and sample payments:

```powershell
powershell -ExecutionPolicy Bypass -File deploy\run-local.ps1
```

It creates `.env` with random passwords if there is none, and prints the addresses, a sandbox API key and how to sign in. Run it again after changing the code; the data stays. Add `-Reset` to delete the local data and start again.

### Step by step

You need the .NET 10 SDK and Docker.

1. Copy [.env.example](.env.example) to `.env` and replace the placeholder passwords. The owner and the application each have a database password; use different ones.
2. Start PostgreSQL, RabbitMQ and a mail catcher:

   ```shell
   docker compose --env-file .env -f deploy/compose.yaml up -d --wait
   ```

3. Load `.env` into your shell. In PowerShell:

   ```powershell
   Get-Content .env | Where-Object { $_ -match '^\w+=' } | ForEach-Object {
     $name, $value = $_ -split '=', 2
     Set-Item "env:$name" $value.Trim('"')
   }
   ```

   In Bash:

   ```bash
   set -a; . ./.env; set +a
   ```

4. Create two encryption keys, by running this twice. Put them in `.env` as `Webhooks__EncryptionKeys__local` and `Identity__EncryptionKeys__local`, then load `.env` again:

   ```shell
   dotnet run --project src/Hosts/AlvorPay.Admin -- generate-encryption-key
   ```

5. Create or update the database, and the account that the API and worker use:

   ```shell
   dotnet run --project src/Hosts/AlvorPay.Admin -- migrate
   ```

   On a new database, EF Core logs two `fail` messages about `__ef_migrations_history`. They are harmless: it looks for the table before creating it. The command succeeded if it ends with `Done`.

6. Run the API, and the worker in a second shell with `.env` loaded:

   ```shell
   dotnet run --project src/Hosts/AlvorPay.Api
   dotnet run --project src/Hosts/AlvorPay.Worker
   ```

7. Check <http://localhost:5080/health/ready> and <http://localhost:5081/health/ready>. Both should answer `Healthy`.

The RabbitMQ console is at <http://localhost:15672>, caught emails at <http://localhost:8025>, and the API description at <http://localhost:5080/openapi/v1.json>.

### Everything in containers

After steps 1 and 4, this replaces steps 2, 5 and 6:

```shell
docker compose --env-file .env -f deploy/compose.yaml --profile app up -d --build --wait
```

Run admin commands with `docker compose --env-file .env -f deploy/compose.yaml run --rm admin <command>`.

### Get an API key

The quickest way creates a merchant, an application and a key, and invites you as its owner and as Alvor staff:

```shell
dotnet run --project src/Hosts/AlvorPay.Admin -- seed-demo you@example.com
```

To do it step by step, each command prints the ID that the next one needs:

```shell
dotnet run --project src/Hosts/AlvorPay.Admin -- register-merchant "My merchant"
dotnet run --project src/Hosts/AlvorPay.Admin -- enable-payment-method <merchant ID> MPESA
dotnet run --project src/Hosts/AlvorPay.Admin -- register-application <merchant ID> "My application"
dotnet run --project src/Hosts/AlvorPay.Admin -- issue-credential <application ID>
curl -H "Authorization: Bearer <API key>" http://localhost:5080/api/v1/applications/current
```

### Create a payment

The settings in `.env.example` send M-Pesa and e-Mola payments to a mock provider:

```shell
curl -i http://localhost:5080/api/v1/payments -H "Authorization: Bearer <API key>" -H "Idempotency-Key: test-1" -H "Content-Type: application/json" -d '{"merchantReference":"ORDER-1","amount":15000,"currency":"MZN","method":"MPESA","customerPhoneNumber":"258841234567"}'
curl -H "Authorization: Bearer <API key>" http://localhost:5080/api/v1/payments/<payment ID>
```

The first answer is `PENDING`. With the worker running, the second is `SUCCEEDED` after about a second. The [phone number](docs/integrations/mock-provider.md) chooses other outcomes.

### Receive webhooks

Register a public https address, and AlvorPay announces finished payments there. More [events](docs/api/webhooks.md#events) can be added at the end of the command. It never contacts private addresses, so testing on your own computer needs a public tunnel.

```shell
dotnet run --project src/Hosts/AlvorPay.Admin -- register-webhook <application ID> https://example.com/hooks
```

[Merchant webhooks](docs/api/webhooks.md) explains the content and how to check the signature.

Run the admin program without arguments to list every command.

## Tests

```shell
dotnet test --solution AlvorPay.slnx
```

The integration tests need Docker. They start their own containers and do not use the ones above.

## Database changes

Restore the tool once with `dotnet tool restore`, then create a migration in the module that owns the table:

```shell
dotnet ef migrations add <Name> --context MerchantsDbContext --startup-project src/Hosts/AlvorPay.Admin --project src/Modules/Merchants/AlvorPay.Modules.Merchants.Infrastructure --output-dir Persistence/Migrations
```

A test fails if the model changes without a migration.
