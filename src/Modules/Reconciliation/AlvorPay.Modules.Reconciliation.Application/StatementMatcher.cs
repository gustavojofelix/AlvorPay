using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Application;

/// <summary>Compares a statement with AlvorPay's records. It knows no file format and no provider.</summary>
public static class StatementMatcher
{
    /// <param name="batchId">The batch that the result belongs to.</param>
    /// <param name="lines">
    /// The statement, with a margin around the period. A line in the margin belongs to the batch of another
    /// day. It only shows here that the money is not missing.
    /// </param>
    /// <param name="succeeded">What succeeded in the period according to AlvorPay.</param>
    /// <param name="known">Every submission that the lines mention and AlvorPay knows.</param>
    /// <param name="from">The start of the period.</param>
    /// <param name="to">The end of the period, which it does not include.</param>
    /// <param name="now">The current time.</param>
    public static MatchedStatement Match(
        Guid batchId,
        IReadOnlyList<StatementLine> lines,
        IReadOnlyList<MoneyRecord> succeeded,
        IReadOnlyList<MoneyRecord> known,
        DateTimeOffset from,
        DateTimeOffset to,
        DateTimeOffset now)
    {
        Dictionary<(ItemKind, string), MoneyRecord> records =
            known.Concat(succeeded).GroupBy(KeyOf).ToDictionary(group => group.Key, group => group.First());
        HashSet<(ItemKind, string)> listed = [];
        List<StatementEntry> entries = [];
        List<ReconciliationItem> items = [];
        foreach (StatementLine line in lines.OrderBy(line => line.OccurredAt))
        {
            (ItemKind Kind, string Reference) key = KeyOf(line);
            bool isRepeated = !listed.Add(key);
            if (line.OccurredAt < from || line.OccurredAt >= to)
            {
                continue;
            }

            StatementEntry entry = new()
            {
                Id = Guid.CreateVersion7(now),
                BatchId = batchId,
                EntryId = line.EntryId,
                Kind = key.Kind,
                Reference = line.Reference,
                ProviderReference = line.ProviderReference,
                AmountMinorUnits = line.Amount.MinorUnits,
                CurrencyCode = line.Amount.Currency.Code,
                OccurredAt = line.OccurredAt.ToUniversalTime(),
            };
            entries.Add(entry);
            MoneyRecord? record = records.GetValueOrDefault(key);
            items.Add(Describe(
                batchId, isRepeated ? MatchResult.Duplicate : Compare(line, record), key, record, entry, now));
        }

        items.AddRange(succeeded.Where(record => !listed.Contains(KeyOf(record))).Select(record =>
            Describe(batchId, MatchResult.MissingAtProvider, KeyOf(record), record, entry: null, now)));
        return new MatchedStatement(entries, items);
    }

    private static MatchResult Compare(StatementLine line, MoneyRecord? record) => record switch
    {
        null => MatchResult.Unexpected,
        { HasMoved: false } => MatchResult.StatusMismatch,
        _ when record.Amount != line.Amount => MatchResult.AmountMismatch,
        _ when record.ProviderReference is not null
            && line.ProviderReference is not null
            && record.ProviderReference != line.ProviderReference => MatchResult.ReferenceMismatch,
        _ => MatchResult.Matched,
    };

    private static ReconciliationItem Describe(
        Guid batchId,
        MatchResult result,
        (ItemKind Kind, string Reference) key,
        MoneyRecord? record,
        StatementEntry? entry,
        DateTimeOffset now) => new()
        {
            Id = Guid.CreateVersion7(now),
            BatchId = batchId,
            Finding = result,
            Kind = key.Kind,
            Reference = key.Reference,
            StatementEntryId = entry?.Id,
            MerchantId = record?.MerchantId,
            PaymentId = record?.PaymentId,
            RefundId = record?.RefundId,
            ExpectedMinorUnits = record?.Amount.MinorUnits,
            ExpectedCurrency = record?.Amount.Currency.Code,
            ExpectedStatus = record?.Status,
            ReportedMinorUnits = entry?.AmountMinorUnits,
            ReportedCurrency = entry?.CurrencyCode,
        };

    private static (ItemKind Kind, string Reference) KeyOf(StatementLine line) =>
        (line.Kind == StatementLineKind.Refund ? ItemKind.Refund : ItemKind.Collection, line.Reference);

    private static (ItemKind Kind, string Reference) KeyOf(MoneyRecord record) =>
        (record.RefundId is null ? ItemKind.Collection : ItemKind.Refund, record.Reference);
}
