using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>A payment that a person must look at, with the evidence that caused it.</summary>
public sealed class PaymentReview : IMerchantOwned
{
    public const int MaxResolutionLength = 1000;

    internal PaymentReview(
        Guid id,
        Guid paymentId,
        Guid merchantId,
        ReviewReason reason,
        string details,
        DateTimeOffset openedAt)
    {
        Id = id;
        PaymentId = paymentId;
        MerchantId = merchantId;
        Reason = reason;
        Details = details;
        OpenedAt = openedAt;
    }

    public Guid Id { get; }

    public Guid PaymentId { get; }

    public Guid MerchantId { get; }

    public ReviewReason Reason { get; }

    public string Details { get; }

    public DateTimeOffset OpenedAt { get; }

    public DateTimeOffset? ClosedAt { get; private set; }

    /// <summary>What the person who closed it found and did.</summary>
    public string? Resolution { get; private set; }

    internal void Close(string resolution, DateTimeOffset now)
    {
        Resolution = resolution;
        ClosedAt = now;
    }
}
