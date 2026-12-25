using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Providers.Contracts;

/// <param name="ProviderReference">The provider's own identifier, when it gave one.</param>
/// <param name="CollectedAmount">The amount the provider says it collected, when it says so.</param>
/// <param name="FailureReason">One of <see cref="FailureReasons"/>, for a failed payment.</param>
public sealed record ProviderResult(
    ProviderOutcome Outcome,
    string? ProviderReference = null,
    Money? CollectedAmount = null,
    string? FailureReason = null)
{
    public static readonly ProviderResult Unknown = new(ProviderOutcome.Unknown);
}
