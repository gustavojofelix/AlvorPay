namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>What providers say they moved, for comparison with AlvorPay's own records.</summary>
public interface IProviderStatements
{
    /// <summary>The providers in this deployment that issue statements.</summary>
    IReadOnlyList<StatementSource> Sources { get; }

    /// <returns>
    /// Every movement from <paramref name="from"/> until just before <paramref name="to"/>, or null when the
    /// provider did not give a complete statement.
    /// </returns>
    Task<IReadOnlyList<StatementLine>?> GetAsync(
        string providerCode,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken);
}
