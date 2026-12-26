using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Tests;

public sealed class PaymentTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly Money Amount = new(15000, Currency.Mzn);
    private static readonly TimeSpan Lease = TimeSpan.FromMinutes(5);

    [Fact]
    public void A_new_payment_is_pending_with_its_history_and_due_at_once()
    {
        Payment payment = Create();

        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(Now, payment.NextActionAt);
        Assert.Equal(
            [(null, PaymentStatus.Created), (PaymentStatus.Created, PaymentStatus.Pending)],
            payment.Transitions.Select(step => (step.FromStatus, step.ToStatus)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void An_amount_must_be_positive(long minorUnits) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(new Money(minorUnits, Currency.Mzn)));

    [Fact]
    public void Only_the_documented_transitions_are_allowed()
    {
        string[] allowed =
        [
            .. from start in Enum.GetValues<PaymentStatus>()
               from end in Enum.GetValues<PaymentStatus>()
               where start.CanBecome(end)
               select $"{start}>{end}",
        ];

        Assert.Equal(
            new[]
            {
                "Created>Pending", "Created>Failed", "Created>Expired", "Created>Cancelled",
                "Pending>Processing", "Pending>Succeeded", "Pending>Failed", "Pending>Expired", "Pending>Cancelled",
                "Processing>Succeeded", "Processing>Failed", "Processing>Expired", "Processing>Cancelled",
            }.Order(StringComparer.Ordinal),
            allowed.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Work_submits_once_and_then_only_checks()
    {
        Payment payment = Create();

        Assert.Equal(PaymentWorkType.Submit, payment.BeginWork(Lease, null, Now));
        Assert.Equal(PaymentWorkType.CheckStatus, payment.BeginWork(Lease, null, Now));
        Assert.Equal(PaymentWorkType.CheckStatus, payment.BeginWork(Lease, null, Now.AddDays(30)));
        Assert.Single(payment.Attempts);
        Assert.Equal(Now.AddDays(30) + Lease, payment.NextActionAt);
    }

    [Fact]
    public void Time_expires_only_a_payment_that_was_never_submitted()
    {
        Payment waiting = Create();
        Payment submitted = Submitted();

        Assert.Equal(PaymentWorkType.None, waiting.BeginWork(Lease, null, waiting.ExpiresAt));
        submitted.BeginWork(Lease, null, submitted.ExpiresAt);

        Assert.Equal(PaymentStatus.Expired, waiting.Status);
        Assert.Null(waiting.NextActionAt);
        Assert.Equal(PaymentStatus.Pending, submitted.Status);
    }

    [Theory]
    [InlineData(PaymentOutcome.Accepted, PaymentStatus.Processing)]
    [InlineData(PaymentOutcome.Unknown, PaymentStatus.Processing)]
    [InlineData(PaymentOutcome.CustomerActionNeeded, PaymentStatus.Pending)]
    [InlineData(PaymentOutcome.Succeeded, PaymentStatus.Succeeded)]
    [InlineData(PaymentOutcome.Failed, PaymentStatus.Failed)]
    [InlineData(PaymentOutcome.Expired, PaymentStatus.Expired)]
    [InlineData(PaymentOutcome.Cancelled, PaymentStatus.Cancelled)]
    public void Evidence_decides_the_status_and_repeating_it_changes_nothing(
        PaymentOutcome outcome,
        PaymentStatus expected)
    {
        Payment payment = Submitted();

        payment.Apply(Evidence(outcome), null, Now);
        int steps = payment.Transitions.Count;
        payment.Apply(Evidence(outcome), null, Now);

        Assert.Equal(expected, payment.Status);
        Assert.Equal(steps, payment.Transitions.Count);
        Assert.Equal(expected.IsFinal(), payment.NextActionAt is null);
        Assert.Empty(payment.Reviews);
    }

    [Fact]
    public void A_different_collected_amount_never_completes_the_payment()
    {
        Payment payment = Submitted();

        payment.Apply(Evidence(PaymentOutcome.Succeeded, new Money(14999, Currency.Mzn)), null, Now);

        Assert.Equal(PaymentStatus.Processing, payment.Status);
        Assert.Equal(ReviewReason.AmountMismatch, Assert.Single(payment.Reviews).Reason);
    }

    [Fact]
    public void A_different_provider_reference_never_completes_the_payment()
    {
        Payment payment = Submitted();
        payment.Apply(new PaymentEvidence(PaymentOutcome.Accepted, TransitionSource.Submission, "A"), null, Now);

        payment.Apply(new PaymentEvidence(PaymentOutcome.Succeeded, TransitionSource.StatusCheck, "B", Amount), null, Now);

        Assert.Equal(PaymentStatus.Processing, payment.Status);
        Assert.Equal("A", payment.ProviderReference);
        Assert.Equal(ReviewReason.ReferenceMismatch, Assert.Single(payment.Reviews).Reason);
    }

    [Theory]
    [InlineData(PaymentOutcome.Failed, PaymentOutcome.Succeeded, 1)]
    [InlineData(PaymentOutcome.Succeeded, PaymentOutcome.Failed, 1)]
    [InlineData(PaymentOutcome.Failed, PaymentOutcome.Expired, 0)]
    [InlineData(PaymentOutcome.Failed, PaymentOutcome.Unknown, 0)]
    public void A_final_status_stays_and_a_contradiction_about_money_opens_a_review(
        PaymentOutcome first,
        PaymentOutcome later,
        int reviews)
    {
        Payment payment = Submitted();
        payment.Apply(Evidence(first), null, Now);
        PaymentStatus final = payment.Status;

        payment.Apply(Evidence(later), null, Now);

        Assert.Equal(final, payment.Status);
        Assert.Null(payment.NextActionAt);
        Assert.Equal(reviews, payment.Reviews.Count);
    }

    [Fact]
    public void Checks_slow_down_to_hourly_and_open_one_review()
    {
        Payment payment = Submitted();
        List<double> delays = [];
        for (int i = 0; i < 15; i++)
        {
            payment.Apply(Evidence(PaymentOutcome.Unknown), null, Now);
            delays.Add((payment.NextActionAt!.Value - Now).TotalSeconds);
        }

        Assert.Equal([5, 10, 20, 40, 80, 160, 320, 640, 1280, 2560, 3600, 3600, 3600, 3600, 3600], delays);
        Assert.Equal(ReviewReason.OutcomeUnknown, Assert.Single(payment.Reviews).Reason);
        Assert.Equal(PaymentStatus.Processing, payment.Status);
    }

    [Fact]
    public void Evidence_without_a_submission_is_a_programming_error() =>
        Assert.Throws<InvalidOperationException>(() => Create().Apply(Evidence(PaymentOutcome.Succeeded), null, Now));

    private static Payment Create(Money? amount = null) => Payment.Create(
        Guid.NewGuid(), Guid.NewGuid(), "ORDER-1", amount ?? Amount, PaymentMethod.Mpesa, "258841234567", "MOCK",
        TimeSpan.FromMinutes(15), null, Now);

    private static Payment Submitted()
    {
        Payment payment = Create();
        payment.BeginWork(Lease, null, Now);
        return payment;
    }

    private static PaymentEvidence Evidence(PaymentOutcome outcome, Money? collected = null) => new(
        outcome,
        TransitionSource.StatusCheck,
        outcome == PaymentOutcome.Succeeded ? "REF" : null,
        outcome == PaymentOutcome.Succeeded ? collected ?? Amount : null);
}
