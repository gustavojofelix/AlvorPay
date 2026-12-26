using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>
/// Money on its way back to a customer. Its amount is reserved on the payment until the provider confirms a
/// failure, so an unclear refund can never lead to giving back more than was collected.
/// </summary>
public sealed class Refund : IMerchantOwned
{
    public const int MaxReasonLength = 500;

    private static readonly TimeSpan FirstCheckDelay = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MaxCheckDelay = TimeSpan.FromHours(1);

    private readonly List<RefundTransition> _transitions = [];

    private Refund(
        Guid id,
        Guid paymentId,
        Guid merchantId,
        Guid applicationId,
        long amountMinorUnits,
        string currencyCode,
        string reason,
        string providerCode,
        string reference,
        RefundStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        PaymentId = paymentId;
        MerchantId = merchantId;
        ApplicationId = applicationId;
        AmountMinorUnits = amountMinorUnits;
        CurrencyCode = currencyCode;
        Reason = reason;
        ProviderCode = providerCode;
        Reference = reference;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public Guid PaymentId { get; }

    public Guid MerchantId { get; }

    public Guid ApplicationId { get; }

    public long AmountMinorUnits { get; }

    public string CurrencyCode { get; }

    public Money Amount => new(
        AmountMinorUnits,
        Currency.TryFromCode(CurrencyCode, out Currency? currency)
            ? currency!
            : throw new InvalidOperationException($"Unsupported currency {CurrencyCode}."));

    /// <summary>Why the merchant gives the money back.</summary>
    public string Reason { get; }

    public string ProviderCode { get; }

    /// <summary>Our unique reference, sent to the provider.</summary>
    public string Reference { get; }

    public string? ProviderReference { get; private set; }

    public RefundStatus Status { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Saved before the provider is called. From then on, the money may have moved.</summary>
    public DateTimeOffset? SubmittedAt { get; private set; }

    /// <summary>When the worker should next look at the refund. Null once nothing is left to do.</summary>
    public DateTimeOffset? NextActionAt { get; private set; }

    public int CheckCount { get; private set; }

    public bool IsFinal => Status is RefundStatus.Succeeded or RefundStatus.Failed;

    public IReadOnlyList<RefundTransition> Transitions => _transitions;

    /// <summary>Creates a refund. Reserve its amount on the payment in the same transaction.</summary>
    public static Refund Create(
        Payment payment,
        long amountMinorUnits,
        string reason,
        string? traceId,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(payment);
        Guid id = Guid.CreateVersion7(now);
        Refund refund = new(
            id,
            payment.Id,
            payment.MerchantId,
            payment.ApplicationId,
            amountMinorUnits,
            payment.CurrencyCode,
            reason.Trim(),
            payment.ProviderCode,
            id.ToString("N"),
            RefundStatus.Pending,
            now,
            now)
        {
            NextActionAt = now,
        };
        refund.AddTransition(null, RefundStatus.Pending, null, traceId, now);
        return refund;
    }

    /// <summary>
    /// Reserves the refund for one worker and decides what to do. Save before acting on the answer: once the
    /// submission is saved, every later call asks for a status check, so it is never sent twice.
    /// </summary>
    public PaymentWorkType BeginWork(TimeSpan lease, string? traceId, DateTimeOffset now)
    {
        if (IsFinal)
        {
            NextActionAt = null;
            return PaymentWorkType.None;
        }

        NextActionAt = now + lease;
        if (SubmittedAt is not null)
        {
            return PaymentWorkType.CheckStatus;
        }

        SubmittedAt = now;
        ChangeStatus(RefundStatus.Processing, null, traceId, now);
        return PaymentWorkType.Submit;
    }

    /// <summary>Applies what the provider said. Repeating it has no further effect.</summary>
    /// <returns>What a person must look at, if the evidence does not fit.</returns>
    public RefundConcern? Apply(RefundEvidence evidence, string? traceId, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        if (SubmittedAt is null)
        {
            throw new InvalidOperationException("A refund that was never submitted has no provider evidence.");
        }

        if (IsFinal)
        {
            bool saysMoneyMoved = evidence.Outcome == PaymentOutcome.Succeeded;
            bool saysNothing = !saysMoneyMoved && evidence.Outcome != PaymentOutcome.Failed;
            return saysNothing || saysMoneyMoved == (Status == RefundStatus.Succeeded)
                ? null
                : new RefundConcern(
                    ReviewReason.ContradictsFinalStatus,
                    $"Refund {Id} is {Status}, but the provider reported {evidence.Outcome}.");
        }

        if (evidence.Outcome == PaymentOutcome.Succeeded
            && evidence.RefundedAmount is { } refunded
            && (refunded.MinorUnits != AmountMinorUnits || refunded.Currency.Code != CurrencyCode))
        {
            ScheduleCheck(now);
            return new RefundConcern(
                ReviewReason.RefundAmountMismatch,
                $"Refund {Id} asked for {AmountMinorUnits} {CurrencyCode}, the provider reported {refunded}.");
        }

        ProviderReference ??= evidence.ProviderReference;
        switch (evidence.Outcome)
        {
            case PaymentOutcome.Succeeded:
                ChangeStatus(RefundStatus.Succeeded, null, traceId, now);
                return null;
            case PaymentOutcome.Failed:
                ChangeStatus(RefundStatus.Failed, evidence.FailureReason ?? "PROVIDER_REJECTED", traceId, now);
                return null;
            default:
                ScheduleCheck(now);
                return CheckCount == Payment.ChecksBeforeReview
                    ? new RefundConcern(
                        ReviewReason.RefundOutcomeUnknown, $"Refund {Id} has no clear answer after {CheckCount} checks.")
                    : null;
        }
    }

    private void ScheduleCheck(DateTimeOffset now)
    {
        TimeSpan delay = FirstCheckDelay * (1 << Math.Min(CheckCount, 10));
        NextActionAt = now + (delay < MaxCheckDelay ? delay : MaxCheckDelay);
        CheckCount++;
    }

    private void ChangeStatus(RefundStatus to, string? reason, string? traceId, DateTimeOffset now)
    {
        AddTransition(Status, to, reason, traceId, now);
        Status = to;
        UpdatedAt = now;
        if (IsFinal)
        {
            NextActionAt = null;
            FailureReason = reason;
        }
    }

    private void AddTransition(
        RefundStatus? from,
        RefundStatus to,
        string? reason,
        string? traceId,
        DateTimeOffset now) =>
        _transitions.Add(new RefundTransition(
            Guid.CreateVersion7(now), Id, MerchantId, from, to, reason, traceId, now));
}
