# Deployment files

| File | Purpose |
|---|---|
| [compose.yaml](compose.yaml) | Local use only: PostgreSQL, RabbitMQ and a mail catcher; with the profile `app` also the hosts, with `web` the web applications, and with `monitoring` Grafana |
| [compose.test.yaml](compose.test.yaml) | Added to compose.yaml for the end-to-end tests: higher rate limits |
| [run-local.ps1](run-local.ps1) | Starts everything on a Windows computer with one command, with demo data |
| [Dockerfile](Dockerfile) | Images for the API, worker and admin program |
| [web.Dockerfile](web.Dockerfile), [web](web) | Images for the four web applications, and their nginx configuration |

The [root README](../README.md#running-locally) explains local use, and [deployment](../docs/operations/deployment.md) what production needs.

Never place secrets here. Hosting and the secrets manager are undecided (OD-T8 in [open decisions](../docs/decisions/open-decisions.md)).
