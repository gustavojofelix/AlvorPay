using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Finds the adapter that issues a statement and turns every fault into a missing statement.</summary>
public sealed partial class ProviderStatements(
    IEnumerable<IPaymentProvider> providers,
    ILogger<ProviderStatements> logger) : IProviderStatements
{
    /// <summary>Statements can be large files, so they get more time than a payment.</summary>
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

    private readonly Dictionary<string, IPaymentStatements> _byCode = providers
        .Where(provider => provider is IPaymentStatements)
        .ToDictionary(provider => provider.Code, provider => (IPaymentStatements)provider);

    public IReadOnlyList<StatementSource> Sources =>
        [.. _byCode.Select(pair => new StatementSource(pair.Key, pair.Value.IsSimulated))];

    public async Task<IReadOnlyList<StatementLine>?> GetAsync(
        string providerCode,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        if (!_byCode.TryGetValue(providerCode, out IPaymentStatements? statements))
        {
            return null;
        }

        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        try
        {
            return await statements.GetStatementAsync(from, to, timeout.Token);
        }
#pragma warning disable CA1031 // Whatever went wrong, there is no statement. The caller tries again.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
#pragma warning restore CA1031
        {
            LogFault(logger, exception, providerCode);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Provider {Provider} gave no statement")]
    private static partial void LogFault(ILogger logger, Exception exception, string provider);
}
