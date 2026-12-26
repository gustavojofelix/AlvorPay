using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

/// <param name="Code">Its short name.</param>
/// <param name="Name">For people.</param>
/// <param name="Readiness"><c>SIMULATION_ONLY</c> or <c>NOT_IMPLEMENTED</c>. No real provider works yet.</param>
/// <param name="Note">What is missing.</param>
/// <param name="IsConfigured">Whether this deployment has it.</param>
/// <param name="IsEnabled">False while staff have turned it off for new payments.</param>
/// <param name="DisabledReason">Why it is off.</param>
/// <param name="PlannedMethods">The payment methods it is meant for.</param>
/// <param name="RoutedMethods">The payment methods that use it now.</param>
/// <param name="Capabilities">What it is verified to support. Null when there is no adapter.</param>
/// <param name="Health"><c>HEALTHY</c>, <c>DEGRADED</c>, <c>DOWN</c> or <c>UNKNOWN</c>, from the latest calls.</param>
/// <param name="LastAnswerAt">When it last answered.</param>
/// <param name="LastFaultAt">When it last did not.</param>
public sealed record ProviderResponse(
    string Code,
    string Name,
    string Readiness,
    string Note,
    bool IsConfigured,
    bool IsEnabled,
    string? DisabledReason,
    IReadOnlyList<string> PlannedMethods,
    IReadOnlyList<string> RoutedMethods,
    ProviderCapabilities? Capabilities,
    string Health,
    DateTimeOffset? LastAnswerAt,
    DateTimeOffset? LastFaultAt);
