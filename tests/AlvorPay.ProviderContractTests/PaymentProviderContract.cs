using System.Text.RegularExpressions;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.ProviderContractTests;

/// <summary>
/// What every adapter must do, whichever provider it serves. Each adapter has a class that inherits this one
/// and prepares the situations below, normally with recorded provider responses.
/// </summary>
public abstract partial class PaymentProviderContract
{
    protected static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    /// <summary>Prepares an adapter and a submission that leads to the situation.</summary>
    protected abstract (IPaymentProvider Provider, PaymentSubmission Submission) Arrange(ProviderSituation situation);

    protected static PaymentSubmission Submission(string method, string phoneNumber) =>
        new(Guid.CreateVersion7().ToString("N"), method, new Money(15000, Currency.Mzn), phoneNumber);

    [Fact]
    public void It_describes_itself()
    {
        (IPaymentProvider provider, _) = Arrange(ProviderSituation.Collects);

        Assert.Matches(CodeFormat(), provider.Code);
        Assert.NotEmpty(provider.SupportedMethods);
        Assert.All(
            provider.SupportedMethods,
            method => Assert.Contains(method, new[] { "MPESA", "EMOLA", "VISA", "MASTERCARD" }));
        Assert.InRange(provider.Timeout, TimeSpan.FromSeconds(1), IPaymentProviders.MaxTimeout);
    }

    [Fact]
    public async Task A_collection_reports_the_exact_amount_and_a_provider_reference()
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(ProviderSituation.Collects);

        ProviderResult result = await provider.SubmitAsync(submission, Cancellation);

        if (result.Outcome != ProviderOutcome.Succeeded)
        {
            // Some providers only confirm later.
            Assert.True(result.Outcome is ProviderOutcome.Accepted or ProviderOutcome.CustomerActionNeeded);
            return;
        }

        Assert.Equal(submission.Amount, result.CollectedAmount);
        Assert.False(string.IsNullOrWhiteSpace(result.ProviderReference));
    }

    [Fact]
    public async Task A_confirmed_refusal_is_failed_with_a_reason()
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(ProviderSituation.Refuses);

        ProviderResult result = await provider.SubmitAsync(submission, Cancellation);

        Assert.Equal(ProviderOutcome.Failed, result.Outcome);
        Assert.Matches(CodeFormat(), result.FailureReason);
    }

    [Theory]
    [InlineData(ProviderSituation.LosesTheAnswer)]
    [InlineData(ProviderSituation.AnswersUnclearly)]
    public async Task An_unclear_answer_is_unknown_and_never_failed(ProviderSituation situation)
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(situation);

        // An adapter may throw for a fault. The router turns that into the same unknown outcome.
        ProviderResult result = await RoutingTests.Route(provider)
            .SubmitAsync(provider.Code, submission, Cancellation);

        Assert.Equal(ProviderOutcome.Unknown, result.Outcome);
    }

    [Fact]
    public async Task A_status_query_finds_a_collection_whose_answer_was_lost()
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(ProviderSituation.LosesTheAnswer);
        if (provider is not IPaymentStatusQuery query)
        {
            Assert.Skip("The provider has no status query.");
            return;
        }

        await RoutingTests.Route(provider).SubmitAsync(provider.Code, submission, Cancellation);
        ProviderResult result = await query.QueryStatusAsync(submission.Reference, Cancellation);

        Assert.Equal(ProviderOutcome.Succeeded, result.Outcome);
        Assert.Equal(submission.Amount, result.CollectedAmount);
    }

    [Theory]
    [InlineData(ProviderSituation.WaitsForTheCustomer, ProviderOutcome.Cancelled)]
    [InlineData(ProviderSituation.Collects, ProviderOutcome.Succeeded)]
    public async Task Cancelling_stops_a_waiting_payment_and_never_hides_a_collection(
        ProviderSituation situation,
        ProviderOutcome expected)
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(situation);
        if (provider is not IPaymentCancellation cancellation)
        {
            Assert.Skip("The provider cannot cancel.");
            return;
        }

        await provider.SubmitAsync(submission, Cancellation);
        ProviderResult result = await cancellation.CancelAsync(submission.Reference, Cancellation);

        Assert.Equal(expected, result.Outcome);
    }

    [Theory]
    [InlineData(15000)]
    [InlineData(5000)]
    public async Task A_refund_reports_the_exact_amount_and_can_be_queried(long minorUnits)
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(ProviderSituation.Collects);
        if (provider is not IPaymentRefunds refunds
            || (minorUnits < submission.Amount.MinorUnits && !refunds.SupportsPartialRefunds))
        {
            Assert.Skip("The provider cannot refund this.");
            return;
        }

        ProviderResult collected = await provider.SubmitAsync(submission, Cancellation);
        RefundSubmission refund = new(
            Guid.CreateVersion7().ToString("N"),
            submission.Reference,
            collected.ProviderReference,
            new Money(minorUnits, Currency.Mzn));
        await refunds.RefundAsync(refund, Cancellation);
        ProviderResult result = await refunds.QueryRefundAsync(refund.Reference, Cancellation);

        Assert.Equal(ProviderOutcome.Succeeded, result.Outcome);
        Assert.Equal(refund.Amount, result.CollectedAmount);
    }

    [Fact]
    public async Task A_statement_lists_collected_money_of_the_period_only()
    {
        (IPaymentProvider provider, PaymentSubmission submission) = Arrange(ProviderSituation.Collects);
        if (provider is not IPaymentStatements statements)
        {
            Assert.Skip("The provider has no statements.");
            return;
        }

        await provider.SubmitAsync(submission, Cancellation);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IReadOnlyList<StatementLine> today =
            await statements.GetStatementAsync(now.AddHours(-1), now.AddHours(1), Cancellation);
        IReadOnlyList<StatementLine> earlier =
            await statements.GetStatementAsync(now.AddDays(-2), now.AddDays(-1), Cancellation);

        StatementLine line = Assert.Single(today);
        Assert.Equal(StatementLineKind.Collection, line.Kind);
        Assert.Equal(submission.Reference, line.Reference);
        Assert.Equal(submission.Amount, line.Amount);
        Assert.Empty(earlier);
    }

    [GeneratedRegex("^[A-Z][A-Z_]*$")]
    private static partial Regex CodeFormat();
}
