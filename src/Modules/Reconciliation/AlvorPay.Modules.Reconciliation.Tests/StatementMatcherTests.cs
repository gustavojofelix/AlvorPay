using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Reconciliation.Application;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Tests;

public sealed class StatementMatcherTests
{
    private static readonly DateTimeOffset From = new(2026, 1, 14, 22, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset To = From.AddDays(1);
    private static readonly DateTimeOffset Noon = From.AddHours(12);

    [Fact]
    public void Money_that_both_sides_know_matches()
    {
        MatchedStatement matched = Match([Line("a")], succeeded: [Record("a")]);

        ReconciliationItem item = Assert.Single(matched.Items);
        Assert.Equal(MatchResult.Matched, item.Finding);
        Assert.False(item.IsOpen);
        Assert.Equal(Assert.Single(matched.Entries).Id, item.StatementEntryId);
    }

    [Fact]
    public void Money_that_only_one_side_knows_is_reported()
    {
        MatchedStatement matched = Match([Line("stranger")], succeeded: [Record("a")]);

        Assert.Equal(
            [("stranger", MatchResult.Unexpected), ("a", MatchResult.MissingAtProvider)],
            matched.Items.Select(item => (item.Reference, item.Finding)));
        Assert.Null(matched.Items[0].MerchantId);
        Assert.Null(matched.Items[1].StatementEntryId);
    }

    [Fact]
    public void Every_repetition_is_a_duplicate()
    {
        MatchedStatement matched = Match([Line("a"), Line("a"), Line("a")], succeeded: [Record("a")]);

        Assert.Equal(
            [MatchResult.Matched, MatchResult.Duplicate, MatchResult.Duplicate],
            matched.Items.Select(item => item.Finding));
    }

    [Fact]
    public void Another_amount_or_currency_is_a_mismatch()
    {
        MatchedStatement matched = Match([Line("a", 15001)], succeeded: [Record("a")]);

        ReconciliationItem item = Assert.Single(matched.Items);
        Assert.Equal(MatchResult.AmountMismatch, item.Finding);
        Assert.Equal((15000, 15001), (item.ExpectedMinorUnits, item.ReportedMinorUnits));
    }

    [Fact]
    public void Money_that_alvorpay_does_not_count_as_moved_is_a_mismatch()
    {
        MatchedStatement matched =
            Match([Line("a")], known: [Record("a") with { Status = "EXPIRED", HasMoved = false }]);

        ReconciliationItem item = Assert.Single(matched.Items);
        Assert.Equal((MatchResult.StatusMismatch, "EXPIRED"), (item.Finding, item.ExpectedStatus));
    }

    [Fact]
    public void Another_provider_reference_is_a_mismatch_only_when_both_are_known()
    {
        StatementLine line = Line("a") with { ProviderReference = "P-2" };

        MatchedStatement different = Match([line], succeeded: [Record("a") with { ProviderReference = "P-1" }]);
        MatchedStatement unknown = Match([line], succeeded: [Record("a")]);

        Assert.Equal(MatchResult.ReferenceMismatch, Assert.Single(different.Items).Finding);
        Assert.Equal(MatchResult.Matched, Assert.Single(unknown.Items).Finding);
    }

    [Fact]
    public void A_line_just_outside_the_day_shows_only_that_the_money_is_not_missing()
    {
        MatchedStatement matched = Match(
            [Line("early") with { OccurredAt = From.AddSeconds(-1) }, Line("late") with { OccurredAt = To }],
            succeeded: [Record("early")]);

        Assert.Empty(matched.Entries);
        Assert.Empty(matched.Items);
    }

    [Fact]
    public void A_refund_never_matches_a_collection()
    {
        MatchedStatement matched = Match(
            [Line("a") with { Kind = StatementLineKind.Refund }], succeeded: [Record("a")]);

        Assert.Equal(
            [(ItemKind.Refund, MatchResult.Unexpected), (ItemKind.Collection, MatchResult.MissingAtProvider)],
            matched.Items.Select(item => (item.Kind, item.Finding)));
    }

    private static MatchedStatement Match(
        IReadOnlyList<StatementLine> lines,
        IReadOnlyList<MoneyRecord>? succeeded = null,
        IReadOnlyList<MoneyRecord>? known = null) =>
        StatementMatcher.Match(Guid.NewGuid(), lines, succeeded ?? [], known ?? succeeded ?? [], From, To, To);

    private static StatementLine Line(string reference, long minorUnits = 15000) => new(
        Guid.NewGuid().ToString(),
        StatementLineKind.Collection,
        reference,
        null,
        new Money(minorUnits, Currency.Mzn),
        Noon);

    private static MoneyRecord Record(string reference) => new(
        reference, Guid.NewGuid(), null, Guid.NewGuid(), null, new Money(15000, Currency.Mzn), "SUCCEEDED", true);
}
