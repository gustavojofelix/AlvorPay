using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Application;

/// <param name="Entries">The lines as the provider gave them.</param>
/// <param name="Items">What the comparison says about each.</param>
public sealed record MatchedStatement(IReadOnlyList<StatementEntry> Entries, IReadOnlyList<ReconciliationItem> Items);
