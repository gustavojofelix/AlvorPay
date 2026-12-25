# Deployment

[compose.yaml](compose.yaml) runs PostgreSQL and RabbitMQ for local development; the [root README](../README.md#running-locally) explains how. Container definitions for the hosts are added when hosting is chosen.

Never place secrets here. Hosting and the secrets manager are undecided (OD-T8 in [open decisions](../docs/decisions/open-decisions.md)). See [environments and operations](../docs/operations/environments.md).
