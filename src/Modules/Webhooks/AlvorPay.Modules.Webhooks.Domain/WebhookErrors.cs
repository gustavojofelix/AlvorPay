using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Webhooks.Domain;

public static class WebhookErrors
{
    public static readonly Error ApplicationNotFound =
        new("APPLICATION_NOT_FOUND", "There is no application with this ID.", ErrorType.NotFound);

    public static readonly Error EndpointNotFound =
        new("WEBHOOK_NOT_FOUND", "There is no active webhook with this ID.", ErrorType.NotFound);

    public static readonly Error InvalidUrl = new(
        "INVALID_WEBHOOK_URL",
        "Use an https address with a public domain name, no user name and no fragment, up to 500 characters.",
        ErrorType.Validation);

    public static readonly Error InvalidEvents = new(
        "INVALID_WEBHOOK_EVENTS",
        "Choose at least one event type, use only known types, and name each once.",
        ErrorType.Validation);

    public static readonly Error AlreadyRegistered = new(
        "WEBHOOK_ALREADY_REGISTERED",
        "The application already has a webhook. Remove it first.",
        ErrorType.Conflict);

    public static readonly Error TooManySecrets = new(
        "TOO_MANY_WEBHOOK_SECRETS",
        "Two secrets are already active. Revoke the old one first.",
        ErrorType.BusinessRule);

    public static readonly Error SecretNotFound =
        new("WEBHOOK_SECRET_NOT_FOUND", "The webhook has no active secret with this ID.", ErrorType.NotFound);

    public static readonly Error LastSecret = new(
        "LAST_WEBHOOK_SECRET",
        "This is the only active secret. Add another one before revoking it.",
        ErrorType.BusinessRule);

    public static readonly Error DeliveryNotFound =
        new("DELIVERY_NOT_FOUND", "There is no delivery with this ID.", ErrorType.NotFound);

    public static readonly Error DeliveryNotDead =
        new("DELIVERY_NOT_DEAD", "Only a delivery that has been given up can be sent again.", ErrorType.BusinessRule);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "Someone else changed this at the same time. Try again.", ErrorType.Conflict);
}
