using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Billing.Domain;

/// <summary>One status change of an invoice. It is never edited or deleted.</summary>
public sealed class InvoiceEvent : IMerchantOwned
{
    public const int MaxNoteLength = 500;

    internal InvoiceEvent(
        Guid id,
        Guid invoiceId,
        Guid merchantId,
        InvoiceStatus toStatus,
        string? note,
        string actor,
        DateTimeOffset occurredAt)
    {
        Id = id;
        InvoiceId = invoiceId;
        MerchantId = merchantId;
        ToStatus = toStatus;
        Note = note;
        Actor = actor;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; }

    public Guid InvoiceId { get; }

    public Guid MerchantId { get; }

    public InvoiceStatus ToStatus { get; }

    /// <summary>The reference of the money, or why the invoice was cancelled.</summary>
    public string? Note { get; }

    /// <summary>Such as <c>user:{ID}</c>, or <c>system</c>.</summary>
    public string Actor { get; }

    public DateTimeOffset OccurredAt { get; }
}
