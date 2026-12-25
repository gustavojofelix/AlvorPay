using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>One status change. It is never edited or deleted.</summary>
public sealed class PaymentTransition : IMerchantOwned
{
    internal PaymentTransition(
        Guid id,
        Guid paymentId,
        Guid merchantId,
        PaymentStatus? fromStatus,
        PaymentStatus toStatus,
        TransitionSource source,
        string? reason,
        string? traceId,
        DateTimeOffset occurredAt)
    {
        Id = id;
        PaymentId = paymentId;
        MerchantId = merchantId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Source = source;
        Reason = reason;
        TraceId = traceId;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; }

    public Guid PaymentId { get; }

    public Guid MerchantId { get; }

    /// <summary>Null for the first record of a payment.</summary>
    public PaymentStatus? FromStatus { get; }

    public PaymentStatus ToStatus { get; }

    public TransitionSource Source { get; }

    public string? Reason { get; }

    public string? TraceId { get; }

    public DateTimeOffset OccurredAt { get; }
}
