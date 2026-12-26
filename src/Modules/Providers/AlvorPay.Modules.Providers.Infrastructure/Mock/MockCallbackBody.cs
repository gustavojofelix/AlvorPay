namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>The mock's own format. It does not imitate any real provider.</summary>
public sealed record MockCallbackBody(
    string EventId,
    string Reference,
    string Outcome,
    string? ProviderReference,
    long? Amount,
    string? Currency,
    string? FailureReason);
