# AlvorPay

AlvorPay is a payment gateway and orchestration platform by Alvor Software Development. It gives applications one API for collecting payments through M-Pesa, e-Mola, Visa and Mastercard, starting in Mozambique.

> **Status: technical foundation only.** Nothing here can process a payment. See the [implementation tracker](docs/IMPLEMENTATION_TRACKER.md).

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
| [tests](tests/README.md) | Tests that span modules |
| [frontend](frontend/README.md) | Angular and Nx workspace |
| [deploy](deploy/README.md) | Container and environment definitions |
| [docs](docs/README.md) | Product, architecture, API, operations and decisions |

## Running locally

You need the .NET 10 SDK and Docker.

1. Copy [.env.example](.env.example) to `.env` and replace the placeholder passwords.
2. Start PostgreSQL and RabbitMQ:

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

4. Run the API, and the worker in a second shell with `.env` loaded:

   ```shell
   dotnet run --project src/Hosts/AlvorPay.Api
   dotnet run --project src/Hosts/AlvorPay.Worker
   ```

5. Check <http://localhost:5080/health/ready> and <http://localhost:5081/health/ready>. Both should answer `Healthy`.

The RabbitMQ console is at <http://localhost:15672>.

## Tests

```shell
dotnet test --solution AlvorPay.slnx
```

The integration tests need Docker. They start their own containers and do not use the ones above.
