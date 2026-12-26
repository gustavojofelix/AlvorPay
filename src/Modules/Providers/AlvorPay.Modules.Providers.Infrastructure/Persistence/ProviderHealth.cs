namespace AlvorPay.Modules.Providers.Infrastructure.Persistence;

/// <summary>How the latest calls to a provider went, from every worker together.</summary>
public sealed class ProviderHealth
{
    private const int FaultsBeforeDegraded = 1;
    private const int FaultsBeforeDown = 5;

    public required string Code { get; init; }

    public DateTimeOffset? LastAnswerAt { get; init; }

    public DateTimeOffset? LastFaultAt { get; init; }

    /// <summary>Calls without an answer since the last one that had one.</summary>
    public int ConsecutiveFaults { get; init; }

    public string Status => ConsecutiveFaults switch
    {
        >= FaultsBeforeDown => "DOWN",
        >= FaultsBeforeDegraded => "DEGRADED",
        _ => "HEALTHY",
    };
}
