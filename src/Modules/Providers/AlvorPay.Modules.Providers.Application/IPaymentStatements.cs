using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Implemented only by adapters whose provider reports what it moved.</summary>
public interface IPaymentStatements
{
    /// <summary>Whether the statements describe money that never existed.</summary>
    bool IsSimulated { get; }

    /// <summary>Returns the whole period or throws. Part of a statement would look like missing money.</summary>
    Task<IReadOnlyList<StatementLine>> GetStatementAsync(
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken);
}
