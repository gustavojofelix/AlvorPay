namespace AlvorPay.Modules.Payments.Contracts;

/// <summary>Payments and refunds as a provider's statement would list them. Reading them changes nothing.</summary>
public interface IMoneyRecords
{
    /// <returns>What succeeded from <paramref name="from"/> until just before <paramref name="to"/>.</returns>
    Task<IReadOnlyList<MoneyRecord>> ListSucceededAsync(
        string providerCode,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken);

    /// <returns>The submissions that exist, whatever their status.</returns>
    Task<IReadOnlyList<MoneyRecord>> FindAsync(
        string providerCode,
        IReadOnlyCollection<string> references,
        CancellationToken cancellationToken);
}
