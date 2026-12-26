# Deployment files

| File | Purpose |
|---|---|
| [compose.yaml](compose.yaml) | Local use only: PostgreSQL, RabbitMQ and a mail catcher; with the profile `app` also the hosts, and with `monitoring` Grafana |
| [Dockerfile](Dockerfile) | Images for the API, worker and admin program |

The [root README](../README.md#running-locally) explains local use, and [deployment](../docs/operations/deployment.md) what production needs.

Never place secrets here. Hosting and the secrets manager are undecided (OD-T8 in [open decisions](../docs/decisions/open-decisions.md)).
