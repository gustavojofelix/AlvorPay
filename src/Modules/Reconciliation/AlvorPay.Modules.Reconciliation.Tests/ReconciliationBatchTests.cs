using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Tests;

public sealed class ReconciliationBatchTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = new(2026, 1, 15);

    [Theory]
    [InlineData(-1, false, true)]
    [InlineData(0, false, false)]
    [InlineData(0, true, true)]
    [InlineData(1, true, false)]
    public void Only_simulated_money_is_compared_before_the_day_is_over(int offset, bool isSimulated, bool isAllowed) =>
        Assert.Equal(
            isAllowed,
            ReconciliationBatch.Create("P", Today.AddDays(offset), isSimulated, Today, Now).IsSuccess);

    [Fact]
    public void A_missing_statement_is_tried_again_and_finally_reported()
    {
        ReconciliationBatch batch = Create();
        DateTimeOffset now = Now;
        for (int attempt = 1; attempt < ReconciliationBatch.MaxAttempts; attempt++)
        {
            batch.Begin(TimeSpan.FromMinutes(1), now);
            batch.RecordMissingStatement(now);
            Assert.Equal(BatchStatus.Pending, batch.Status);
            Assert.True(batch.NextActionAt > now);
            now = batch.NextActionAt.Value;
        }

        batch.Begin(TimeSpan.FromMinutes(1), now);
        batch.RecordMissingStatement(now);

        Assert.Equal(BatchStatus.Failed, batch.Status);
        Assert.Null(batch.NextActionAt);
    }

    [Fact]
    public void A_finished_batch_cannot_be_finished_again()
    {
        ReconciliationBatch batch = Create();
        batch.Complete(2, 1, 1, Now);

        Assert.Throws<InvalidOperationException>(() => batch.Complete(0, 0, 0, Now));
        batch.Supersede();
        Assert.Equal(BatchStatus.Superseded, batch.Status);
    }

    [Fact]
    public void A_discrepancy_is_explained_once_and_the_explanation_survives_a_repeat()
    {
        ReconciliationItem item = Item();
        ReconciliationItem repeated = Item();
        ReconciliationItem changed = Item(reported: 3);

        Assert.Equal(ReconciliationErrors.InvalidResolution, item.Resolve(" ", "user:1", Now).Error);
        Assert.True(item.Resolve("The partner corrected it.", "user:1", Now).IsSuccess);
        Assert.Equal(ReconciliationErrors.ItemNotOpen, item.Resolve("Again.", "user:1", Now).Error);
        repeated.CopyResolution(item);
        changed.CopyResolution(item);

        Assert.False(repeated.IsOpen);
        Assert.Equal("The partner corrected it.", repeated.Resolution);
        Assert.True(changed.IsOpen);
    }

    private static ReconciliationBatch Create() =>
        ReconciliationBatch.Create("P", Today.AddDays(-1), false, Today, Now).Value;

    private static ReconciliationItem Item(long reported = 2) => new()
    {
        Id = Guid.NewGuid(),
        BatchId = Guid.NewGuid(),
        Finding = MatchResult.AmountMismatch,
        Kind = ItemKind.Collection,
        Reference = "a",
        ExpectedMinorUnits = 1,
        ReportedMinorUnits = reported,
    };
}
