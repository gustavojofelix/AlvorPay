namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

/// <param name="ResponseBody">The start of an unsuccessful answer.</param>
/// <param name="Error">Why no answer arrived, such as <c>TIMEOUT</c>.</param>
public sealed record WebhookAttemptResponse(
    Guid Id,
    DateTimeOffset StartedAt,
    int? DurationMilliseconds,
    int? ResponseStatus,
    string? ResponseBody,
    string? Error);
