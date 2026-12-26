using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>
/// A request to collect money from a customer. Its status follows provider evidence only, and an unclear
/// outcome is never treated as a failure.
/// </summary>
public sealed class Payment : IMerchantOwned
{
    /// <summary>After this many checks without a clear answer, a person is asked to look.</summary>
    public const int ChecksBeforeReview = 10;

    private static readonly TimeSpan FirstCheckDelay = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MaxCheckDelay = TimeSpan.FromHours(1);

    private readonly List<PaymentAttempt> _attempts = [];
    private readonly List<PaymentTransition> _transitions = [];
    private readonly List<PaymentReview> _reviews = [];

    private Payment(
        Guid id,
        Guid merchantId,
        Guid applicationId,
        string merchantReference,
        long amountMinorUnits,
        string currencyCode,
        PaymentMethod method,
        string customerPhoneNumber,
        string providerCode,
        PaymentStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt,
        DateTimeOffset expiresAt)
    {
        Id = id;
        MerchantId = merchantId;
        ApplicationId = applicationId;
        MerchantReference = merchantReference;
        AmountMinorUnits = amountMinorUnits;
        CurrencyCode = currencyCode;
        Method = method;
        CustomerPhoneNumber = customerPhoneNumber;
        ProviderCode = providerCode;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid ApplicationId { get; }

    /// <summary>The merchant's own reference. Several payments may share one, for example after a failure.</summary>
    public string MerchantReference { get; }

    public long AmountMinorUnits { get; }

    public string CurrencyCode { get; }

    public Money Amount => new(
        AmountMinorUnits,
        Currency.TryFromCode(CurrencyCode, out Currency? currency)
            ? currency!
            : throw new InvalidOperationException($"Unsupported currency {CurrencyCode}."));

    public PaymentMethod Method { get; }

    /// <summary>Personal data. Mask it wherever it is shown.</summary>
    public string CustomerPhoneNumber { get; }

    /// <summary>Chosen when the payment is created, so a later routing change does not affect it.</summary>
    public string ProviderCode { get; }

    public string? ProviderReference { get; private set; }

    public PaymentStatus Status { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>A payment not submitted by now never will be. It does not limit a submitted payment.</summary>
    public DateTimeOffset ExpiresAt { get; }

    /// <summary>When the worker should next look at the payment. Null once nothing is left to do.</summary>
    public DateTimeOffset? NextActionAt { get; private set; }

    public int CheckCount { get; private set; }

    public PaymentDetails Details { get; private set; } = new();

    /// <summary>The checkout session in which the customer paid, if there was one.</summary>
    public Guid? CheckoutSessionId { get; private set; }

    /// <summary>Separate from the status, because collecting money and paying it out are different things.</summary>
    public SettlementStatus Settlement { get; private set; }

    /// <summary>When someone asked to stop the payment after it was sent to the provider.</summary>
    public DateTimeOffset? CancelRequestedAt { get; private set; }

    /// <summary>When the provider was asked. It is asked once.</summary>
    public DateTimeOffset? CancelSentAt { get; private set; }

    /// <summary>Refunds that have succeeded or still could. Never more than the amount.</summary>
    public long ReservedRefundMinorUnits { get; private set; }

    public long RefundedMinorUnits { get; private set; }

    public long RefundableMinorUnits =>
        Status == PaymentStatus.Succeeded ? AmountMinorUnits - ReservedRefundMinorUnits : 0;

    public IReadOnlyList<PaymentAttempt> Attempts => _attempts;

    public IReadOnlyList<PaymentTransition> Transitions => _transitions;

    public IReadOnlyList<PaymentReview> Reviews => _reviews;

    /// <summary>Records a payment and queues it for submission.</summary>
    public static Payment Create(
        Guid merchantId,
        Guid applicationId,
        string merchantReference,
        Money amount,
        PaymentMethod method,
        string customerPhoneNumber,
        string providerCode,
        TimeSpan timeToSubmit,
        string? traceId,
        DateTimeOffset now,
        PaymentDetails? details = null,
        Guid? checkoutSessionId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(merchantReference);
        ArgumentNullException.ThrowIfNull(amount);
        if (!amount.IsPositive)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "A payment must be greater than zero.");
        }

        Payment payment = new(
            Guid.CreateVersion7(now),
            merchantId,
            applicationId,
            merchantReference,
            amount.MinorUnits,
            amount.Currency.Code,
            method,
            customerPhoneNumber,
            providerCode,
            PaymentStatus.Created,
            now,
            now,
            now + timeToSubmit)
        {
            Details = details ?? new PaymentDetails(),
            CheckoutSessionId = checkoutSessionId,
        };
        payment.AddTransition(null, PaymentStatus.Created, TransitionSource.Api, null, traceId, now);
        payment.ChangeStatus(PaymentStatus.Pending, TransitionSource.Api, "QUEUED", traceId, now);
        payment.NextActionAt = now;
        return payment;
    }

    /// <summary>
    /// Reserves the payment for one worker and decides what to do. Save before acting on the answer: once an
    /// attempt is saved, every later call asks for a status check, so a payment is never submitted twice.
    /// </summary>
    /// <param name="lease">How long other workers leave the payment alone.</param>
    public PaymentWorkType BeginWork(TimeSpan lease, string? traceId, DateTimeOffset now)
    {
        if (Status.IsFinal())
        {
            NextActionAt = null;
            return PaymentWorkType.None;
        }

        if (_attempts.Count > 0)
        {
            NextActionAt = now + lease;
            if (CancelRequestedAt is null || CancelSentAt is not null)
            {
                return PaymentWorkType.CheckStatus;
            }

            CancelSentAt = now;
            return PaymentWorkType.Cancel;
        }

        if (now >= ExpiresAt)
        {
            ChangeStatus(PaymentStatus.Expired, TransitionSource.TimeLimit, "NOT_SUBMITTED_IN_TIME", traceId, now);
            return PaymentWorkType.None;
        }

        Guid attemptId = Guid.CreateVersion7(now);
        _attempts.Add(new PaymentAttempt(attemptId, Id, MerchantId, ProviderCode, attemptId.ToString("N"), now));
        UpdatedAt = now;
        NextActionAt = now + lease;
        return PaymentWorkType.Submit;
    }

    /// <summary>
    /// Applies what a provider said. The same evidence can arrive many times without further effect. Evidence
    /// that does not fit the payment opens a review instead of changing the status.
    /// </summary>
    public void Apply(PaymentEvidence evidence, string? traceId, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        if (_attempts.Count == 0)
        {
            throw new InvalidOperationException("A payment that was never submitted has no provider evidence.");
        }

        if (evidence.Source == TransitionSource.Submission)
        {
            _attempts[^1].RecordAnswer(evidence.Outcome, now);
        }

        if (!FitsPayment(evidence, now))
        {
            KeepWaiting(evidence.Source, traceId, now);
            return;
        }

        ProviderReference ??= evidence.ProviderReference;
        switch (evidence.Outcome)
        {
            case PaymentOutcome.Succeeded:
                Finish(PaymentStatus.Succeeded, evidence, null, traceId, now);
                break;
            case PaymentOutcome.Failed:
                Finish(PaymentStatus.Failed, evidence, evidence.FailureReason ?? "PROVIDER_REJECTED", traceId, now);
                break;
            case PaymentOutcome.Expired:
                Finish(PaymentStatus.Expired, evidence, "CUSTOMER_DID_NOT_RESPOND", traceId, now);
                break;
            case PaymentOutcome.Cancelled:
                Finish(PaymentStatus.Cancelled, evidence, "CANCELLED", traceId, now);
                break;
            case PaymentOutcome.CustomerActionNeeded when Status == PaymentStatus.Pending:
                ScheduleCheck(now);
                break;
            default:
                KeepWaiting(evidence.Source, traceId, now);
                break;
        }
    }

    /// <summary>
    /// Stops the payment. At once if nothing was sent. Otherwise the worker asks the provider, whose answer
    /// decides, because the customer may already have paid. Repeating it has no effect.
    /// </summary>
    public Result RequestCancellation(bool providerCanCancel, string? traceId, DateTimeOffset now)
    {
        if (Status == PaymentStatus.Cancelled || (CancelRequestedAt is not null && !Status.IsFinal()))
        {
            return Result.Success();
        }

        if (Status.IsFinal())
        {
            return Result.Failure(PaymentErrors.NotCancellable);
        }

        if (_attempts.Count == 0)
        {
            ChangeStatus(PaymentStatus.Cancelled, TransitionSource.Api, "CANCELLED", traceId, now);
            return Result.Success();
        }

        if (!providerCanCancel)
        {
            return Result.Failure(PaymentErrors.CancellationNotSupported);
        }

        CancelRequestedAt = now;
        UpdatedAt = now;

        // While the submission is still running, its worker keeps the payment. The next check then cancels.
        if (_attempts[^1].AnsweredAt is not null)
        {
            NextActionAt = now;
        }

        return Result.Success();
    }

    /// <summary>Sets an amount aside for a refund, so that all refunds together never exceed the payment.</summary>
    public Result ReserveRefund(long minorUnits, DateTimeOffset now)
    {
        if (Status != PaymentStatus.Succeeded)
        {
            return Result.Failure(PaymentErrors.PaymentNotRefundable);
        }

        if (minorUnits <= 0 || minorUnits > RefundableMinorUnits)
        {
            return Result.Failure(PaymentErrors.RefundTooLarge);
        }

        ReservedRefundMinorUnits += minorUnits;
        UpdatedAt = now;
        return Result.Success();
    }

    /// <summary>Records the result of a refund that was reserved. A failed one frees its amount.</summary>
    public void FinishRefund(long minorUnits, bool isSucceeded, DateTimeOffset now)
    {
        if (minorUnits <= 0 || minorUnits > ReservedRefundMinorUnits - RefundedMinorUnits)
        {
            throw new InvalidOperationException("The refund was not reserved.");
        }

        if (isSucceeded)
        {
            RefundedMinorUnits += minorUnits;
        }
        else
        {
            ReservedRefundMinorUnits -= minorUnits;
        }

        UpdatedAt = now;
    }

    /// <summary>Asks a person to look at the payment. Repeating an open reason has no effect.</summary>
    public void OpenReview(ReviewReason reason, string details, DateTimeOffset now)
    {
        if (_reviews.Exists(review => review.Reason == reason && review.ClosedAt is null))
        {
            return;
        }

        _reviews.Add(new PaymentReview(Guid.CreateVersion7(now), Id, MerchantId, reason, details, now));
        UpdatedAt = now;
    }

    /// <summary>
    /// Closes a review with an explanation. An unfinished payment keeps its reviews open, because it would
    /// otherwise disappear from the list while the customer's money is unaccounted for.
    /// </summary>
    public Result CloseReview(Guid reviewId, string resolution, DateTimeOffset now)
    {
        PaymentReview? review = _reviews.Find(candidate => candidate.Id == reviewId && candidate.ClosedAt is null);
        if (review is null)
        {
            return Result.Failure(PaymentErrors.ReviewNotFound);
        }

        if (string.IsNullOrWhiteSpace(resolution) || resolution.Length > PaymentReview.MaxResolutionLength)
        {
            return Result.Failure(PaymentErrors.InvalidResolution);
        }

        if (!Status.IsFinal())
        {
            return Result.Failure(PaymentErrors.PaymentNotFinished);
        }

        review.Close(resolution.Trim(), now);
        return Result.Success();
    }

    /// <summary>Records that the provider's reference already belongs to another payment.</summary>
    public void RefuseSharedReference(string? providerReference, string? traceId, DateTimeOffset now)
    {
        OpenReview(
            ReviewReason.ReferenceMismatch,
            $"The provider reference {providerReference} already belongs to another payment.",
            now);
        KeepWaiting(TransitionSource.StatusCheck, traceId, now);
    }

    private bool FitsPayment(PaymentEvidence evidence, DateTimeOffset now)
    {
        if (evidence.ProviderReference is not null
            && ProviderReference is not null
            && evidence.ProviderReference != ProviderReference)
        {
            OpenReview(
                ReviewReason.ReferenceMismatch,
                $"Expected provider reference {ProviderReference}, received {evidence.ProviderReference}.",
                now);
            return false;
        }

        if (evidence.Outcome == PaymentOutcome.Succeeded
            && evidence.CollectedAmount is not null
            && evidence.CollectedAmount != Amount)
        {
            OpenReview(
                ReviewReason.AmountMismatch,
                $"Expected {Amount}, the provider reported {evidence.CollectedAmount} for {evidence.ProviderReference}.",
                now);
            return false;
        }

        return true;
    }

    private void Finish(
        PaymentStatus status,
        PaymentEvidence evidence,
        string? reason,
        string? traceId,
        DateTimeOffset now)
    {
        if (!Status.IsFinal())
        {
            ChangeStatus(status, evidence.Source, reason, traceId, now);
            return;
        }

        // Only a disagreement about whether money moved matters. Failed and expired both mean it did not.
        if (Status != status && (Status == PaymentStatus.Succeeded || status == PaymentStatus.Succeeded))
        {
            OpenReview(
                ReviewReason.ContradictsFinalStatus,
                $"The payment is {Status}, but the provider reported {evidence.Outcome}.",
                now);
        }
    }

    private void KeepWaiting(TransitionSource source, string? traceId, DateTimeOffset now)
    {
        if (Status.IsFinal())
        {
            return;
        }

        if (Status == PaymentStatus.Pending)
        {
            ChangeStatus(PaymentStatus.Processing, source, null, traceId, now);
        }

        ScheduleCheck(now);
    }

    private void ScheduleCheck(DateTimeOffset now)
    {
        TimeSpan delay = FirstCheckDelay * (1 << Math.Min(CheckCount, 10));
        NextActionAt = now + (delay < MaxCheckDelay ? delay : MaxCheckDelay);
        CheckCount++;
        if (CheckCount == ChecksBeforeReview)
        {
            OpenReview(ReviewReason.OutcomeUnknown, $"No clear answer after {CheckCount} checks.", now);
        }
    }

    private void ChangeStatus(
        PaymentStatus to,
        TransitionSource source,
        string? reason,
        string? traceId,
        DateTimeOffset now)
    {
        if (!Status.CanBecome(to))
        {
            throw new InvalidOperationException($"A payment cannot change from {Status} to {to}.");
        }

        AddTransition(Status, to, source, reason, traceId, now);
        Status = to;
        UpdatedAt = now;
        if (to.IsFinal())
        {
            NextActionAt = null;
            FailureReason = to == PaymentStatus.Succeeded ? null : reason;
            Settlement = to == PaymentStatus.Succeeded ? SettlementStatus.Awaiting : SettlementStatus.NotDue;
        }
    }

    private void AddTransition(
        PaymentStatus? from,
        PaymentStatus to,
        TransitionSource source,
        string? reason,
        string? traceId,
        DateTimeOffset now) =>
        _transitions.Add(new PaymentTransition(
            Guid.CreateVersion7(now), Id, MerchantId, from, to, source, reason, traceId, now));
}
