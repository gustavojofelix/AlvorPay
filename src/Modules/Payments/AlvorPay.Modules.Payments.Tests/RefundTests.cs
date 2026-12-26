using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Tests;

public sealed class RefundTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Lease = TimeSpan.FromMinutes(5);

    [Fact]
    public void Refunds_together_never_exceed_the_payment()
    {
        Payment payment = Succeeded(15000);

        Assert.True(payment.ReserveRefund(10000, Now).IsSuccess);
        Assert.Equal(PaymentErrors.RefundTooLarge, payment.ReserveRefund(5001, Now).Error);
        Assert.Equal(PaymentErrors.RefundTooLarge, payment.ReserveRefund(0, Now).Error);
        Assert.Equal(PaymentErrors.RefundTooLarge, payment.ReserveRefund(-1, Now).Error);
        Assert.True(payment.ReserveRefund(5000, Now).IsSuccess);

        Assert.Equal(0, payment.RefundableMinorUnits);
        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
    }

    [Fact]
    public void Only_a_refund_that_failed_frees_its_amount()
    {
        Payment payment = Succeeded(15000);
        payment.ReserveRefund(10000, Now);
        payment.ReserveRefund(5000, Now);

        payment.FinishRefund(10000, isSucceeded: false, Now);
        payment.FinishRefund(5000, isSucceeded: true, Now);

        Assert.Equal(10000, payment.RefundableMinorUnits);
        Assert.Equal(5000, payment.RefundedMinorUnits);
        Assert.Throws<InvalidOperationException>(() => payment.FinishRefund(1, isSucceeded: true, Now));
    }

    [Theory]
    [InlineData(PaymentOutcome.Failed)]
    [InlineData(PaymentOutcome.Unknown)]
    public void Only_a_succeeded_payment_can_be_refunded(PaymentOutcome outcome) =>
        Assert.Equal(PaymentErrors.PaymentNotRefundable, Paid(15000, outcome).ReserveRefund(1, Now).Error);

    [Fact]
    public void A_refund_is_submitted_once_and_then_only_checked()
    {
        Refund refund = Create();

        Assert.Equal(PaymentWorkType.Submit, refund.BeginWork(Lease, null, Now));
        Assert.Equal(PaymentWorkType.CheckStatus, refund.BeginWork(Lease, null, Now.AddDays(30)));

        Assert.Equal(RefundStatus.Processing, refund.Status);
        Assert.Equal(
            [(null, RefundStatus.Pending), (RefundStatus.Pending, RefundStatus.Processing)],
            refund.Transitions.Select(step => (step.FromStatus, step.ToStatus)));
    }

    [Theory]
    [InlineData(PaymentOutcome.Succeeded, RefundStatus.Succeeded)]
    [InlineData(PaymentOutcome.Failed, RefundStatus.Failed)]
    [InlineData(PaymentOutcome.Unknown, RefundStatus.Processing)]
    [InlineData(PaymentOutcome.Accepted, RefundStatus.Processing)]
    [InlineData(PaymentOutcome.Expired, RefundStatus.Processing)]
    public void Only_a_clear_answer_finishes_a_refund(PaymentOutcome outcome, RefundStatus expected)
    {
        Refund refund = Submitted();

        RefundConcern? concern = refund.Apply(new RefundEvidence(outcome), null, Now);

        Assert.Null(concern);
        Assert.Equal(expected, refund.Status);
        Assert.Equal(refund.IsFinal, refund.NextActionAt is null);
    }

    [Fact]
    public void Another_amount_is_reported_and_never_completes_the_refund()
    {
        Refund refund = Submitted();

        RefundConcern? concern = refund.Apply(
            new RefundEvidence(PaymentOutcome.Succeeded, "R", new Money(4999, Currency.Mzn)), null, Now);

        Assert.Equal(ReviewReason.RefundAmountMismatch, concern!.Reason);
        Assert.Equal(RefundStatus.Processing, refund.Status);
    }

    [Fact]
    public void A_contradiction_is_reported_and_a_repeat_is_not()
    {
        Refund refund = Submitted();
        refund.Apply(new RefundEvidence(PaymentOutcome.Failed), null, Now);

        Assert.Null(refund.Apply(new RefundEvidence(PaymentOutcome.Failed), null, Now));
        Assert.Null(refund.Apply(new RefundEvidence(PaymentOutcome.Unknown), null, Now));
        RefundConcern? concern = refund.Apply(new RefundEvidence(PaymentOutcome.Succeeded), null, Now);

        Assert.Equal(ReviewReason.ContradictsFinalStatus, concern!.Reason);
        Assert.Equal(RefundStatus.Failed, refund.Status);
    }

    [Fact]
    public void An_outcome_that_stays_unknown_is_reported_once()
    {
        Refund refund = Submitted();

        RefundConcern?[] concerns =
        [
            .. Enumerable.Range(0, 20)
                .Select(_ => refund.Apply(new RefundEvidence(PaymentOutcome.Unknown), null, Now)),
        ];

        Assert.Equal(ReviewReason.RefundOutcomeUnknown, Assert.Single(concerns, concern => concern is not null)!.Reason);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_unsent_payment_is_cancelled_at_once(bool providerCanCancel)
    {
        Payment payment = New(15000);

        Assert.True(payment.RequestCancellation(providerCanCancel, null, Now).IsSuccess);
        Assert.True(payment.RequestCancellation(providerCanCancel, null, Now).IsSuccess);

        Assert.Equal(PaymentStatus.Cancelled, payment.Status);
        Assert.Equal(PaymentWorkType.None, payment.BeginWork(Lease, null, Now));
        Assert.Empty(payment.Attempts);
    }

    [Fact]
    public void A_sent_payment_is_cancelled_only_by_the_provider()
    {
        Payment payment = Paid(15000, PaymentOutcome.CustomerActionNeeded);

        Assert.Equal(PaymentErrors.CancellationNotSupported, payment.RequestCancellation(false, null, Now).Error);
        Assert.True(payment.RequestCancellation(true, null, Now).IsSuccess);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(PaymentWorkType.Cancel, payment.BeginWork(Lease, null, Now));
        Assert.Equal(PaymentWorkType.CheckStatus, payment.BeginWork(Lease, null, Now));
        payment.Apply(new PaymentEvidence(PaymentOutcome.Cancelled, TransitionSource.Cancellation), null, Now);

        Assert.Equal(PaymentStatus.Cancelled, payment.Status);
        Assert.Equal(SettlementStatus.NotDue, payment.Settlement);
    }

    [Fact]
    public void A_customer_who_was_faster_has_paid()
    {
        Payment payment = Paid(15000, PaymentOutcome.CustomerActionNeeded);
        payment.RequestCancellation(true, null, Now);
        payment.BeginWork(Lease, null, Now);

        payment.Apply(
            new PaymentEvidence(
                PaymentOutcome.Succeeded, TransitionSource.Cancellation, "REF", new Money(15000, Currency.Mzn)),
            null,
            Now);
        Result late = payment.RequestCancellation(true, null, Now);

        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Equal(SettlementStatus.Awaiting, payment.Settlement);
        Assert.Equal(PaymentErrors.NotCancellable, late.Error);
    }

    [Fact]
    public void Cancelling_leaves_a_running_submission_alone()
    {
        Payment payment = New(15000);
        payment.BeginWork(Lease, null, Now);

        payment.RequestCancellation(true, null, Now);

        Assert.Equal(Now + Lease, payment.NextActionAt);
    }

    private static Refund Create()
    {
        Payment payment = Succeeded(15000);
        payment.ReserveRefund(5000, Now);
        return Refund.Create(payment, 5000, "Returned goods", null, Now);
    }

    private static Refund Submitted()
    {
        Refund refund = Create();
        refund.BeginWork(Lease, null, Now);
        return refund;
    }

    private static Payment New(long amount) => Payment.Create(
        Guid.NewGuid(), Guid.NewGuid(), "ORDER-1", new Money(amount, Currency.Mzn), PaymentMethod.Mpesa,
        "258841234567", "MOCK", TimeSpan.FromMinutes(15), null, Now);

    private static Payment Succeeded(long amount) => Paid(amount, PaymentOutcome.Succeeded);

    private static Payment Paid(long amount, PaymentOutcome outcome)
    {
        Payment payment = New(amount);
        payment.BeginWork(Lease, null, Now);
        payment.Apply(new PaymentEvidence(outcome, TransitionSource.Submission), null, Now);
        return payment;
    }
}
