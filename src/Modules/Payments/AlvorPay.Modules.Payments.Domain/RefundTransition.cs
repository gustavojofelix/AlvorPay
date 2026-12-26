using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>One status change of a refund. It is never edited or deleted.</summary>
public sealed class RefundTransition : IMerchantOwned
{
    internal RefundTransition(
        Guid id,
        Guid refundId,
        Guid merchantId,
        RefundStatus? fromStatus,
        RefundStatus toStatus,
        string? reason,
        string? traceId,
        DateTimeOffset occurredAt)
    {
        Id = id;
        RefundId = refundId;
        MerchantId = merchantId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Reason = reason;
        TraceId = traceId;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; }

    public Guid RefundId { get; }

    public Guid MerchantId { get; }

    /// <summary>Null for the first record of a refund.</summary>
    public RefundStatus? FromStatus { get; }

    public RefundStatus ToStatus { get; }

    public string? Reason { get; }

    public string? TraceId { get; }

    public DateTimeOffset OccurredAt { get; }
}
