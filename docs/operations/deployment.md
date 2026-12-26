# Deployment

Nothing is deployed, and hosting is undecided (OD-T8). This page describes what the repository provides and what any hosting must do. Following it does not make AlvorPay ready for production; the [production gate](../product/scope-and-roadmap.md#production-gate) lists what else is needed.

## Images

[deploy/Dockerfile](../../deploy/Dockerfile) builds three images from the same source:

```shell
docker build -f deploy/Dockerfile --target api -t alvorpay-api .
docker build -f deploy/Dockerfile --target worker -t alvorpay-worker .
docker build -f deploy/Dockerfile --target admin -t alvorpay-admin .
```

[deploy/web.Dockerfile](../../deploy/web.Dockerfile) builds the four web applications, each with its own target: `merchant-portal`, `developer-portal`, `admin-portal` and `checkout`. Each image serves its files and passes the API requests of its pages on, so that both share one origin. They can be deployed and replaced independently.

```shell
docker build -f deploy/web.Dockerfile --target checkout -t alvorpay-checkout .
```

All images run without root rights, listen on port 8080 and need only `/tmp` to be writable. Rebuild them at least monthly, because the base image receives security updates.

## Order of a release

1. Back up the database.
2. Run `alvorpay-admin migrate` with the owner's connection string. Only this step receives it.
3. Replace the workers.
4. Replace the API.
5. Replace the web applications. They need an API that is at least as new.

Migrations must work with the previous version of the code, because both run for a moment. To go back, deploy the previous images. Do not undo a migration; write a new one.

Several API and worker instances can run together. Each API instance counts rate limits on its own.

## Settings that production needs

[.env.example](../../.env.example) lists every setting. The hosts refuse to start when a required one is missing.

| Setting | API | Worker | Secret |
|---|---|---|---|
| `ConnectionStrings:AlvorPay` | Yes | Yes | Yes |
| `ApiCredentials:Environment` = `Live` | Yes | Yes | No |
| `Webhooks:ActiveEncryptionKey`, `Webhooks:EncryptionKeys:*` | Yes | Yes | Yes |
| `Identity:ActiveEncryptionKey`, `Identity:EncryptionKeys:*` | Yes | Yes | Yes |
| `Identity:PortalUrl` | Yes | Yes | No |
| `Payments:CheckoutUrl` | Yes | No | No |
| `TrustedProxies` | Yes | No | No |
| `RabbitMq:*`, with `UseTls` | No | Yes | Password |
| `Email:*`, with TLS | No | Yes | Password |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | Yes | Yes | No |

Set `ASPNETCORE_ENVIRONMENT` to `Production` for real money. That turns on these refusals:

- the mock provider, and signing in without a second factor
- email without TLS
- any request without https, except health checks

## The web applications

The same images serve sandbox and production. Nothing about an environment is built in; the page asks the API whether payments are simulated.

| Setting | Meaning |
|---|---|
| `API_URL` | Where the API is, inside the network. `http://api:8080` by default |
| `TRUSTED_PROXY` | The network of the proxy that ends TLS. Only its `X-Forwarded-For` and `X-Forwarded-Proto` are believed |

List the addresses of the web containers in `TrustedProxies` of the API. Otherwise every customer shares one rate limit, and production refuses the requests.

Each application needs a host name of its own, because a session cookie belongs to one host. A sandbox needs its own set. The names are not decided; this is the intended shape:

| Application | Production | Sandbox | Setting that must match |
|---|---|---|---|
| Merchant portal | `portal.<domain>` | `portal.sandbox.<domain>` | `Identity:PortalUrl` |
| Developer portal | `developers.<domain>` | `developers.sandbox.<domain>` | None |
| Admin portal | `admin.<domain>`, reachable by staff only | `admin.sandbox.<domain>` | `Identity:AdminPortalUrl` |
| Checkout | `checkout.<domain>` | `checkout.sandbox.<domain>` | `Payments:CheckoutUrl`, ending in `/checkout` |
| API for merchants and provider callbacks | `api.<domain>` | `api.sandbox.<domain>` | None |

There is no CORS. A page on another host cannot call the API, and that is intended.

## In front of the API

A proxy or load balancer ends TLS. It must:

- serve the portals and `/api` from one origin
- overwrite `X-Forwarded-For` and `X-Forwarded-Proto`, and be listed in `TrustedProxies`. Otherwise the API sees every request as coming from the proxy without https, and refuses it
- keep `/health` and port 8080 off the public internet

## Health

| Path | Answers 200 when |
|---|---|
| `/health/live` | The process responds. Use it to restart an instance |
| `/health/ready` | API: PostgreSQL answers. Worker: PostgreSQL and RabbitMQ answer, and every processing loop had a successful pass in the last ten minutes |

The state of a payment provider is not part of these checks, because restarting AlvorPay would not help. Staff see it at `GET /api/v1/admin/providers`.
