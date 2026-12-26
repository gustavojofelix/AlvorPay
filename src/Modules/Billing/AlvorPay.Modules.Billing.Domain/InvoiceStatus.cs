namespace AlvorPay.Modules.Billing.Domain;

public enum InvoiceStatus
{
    /// <summary>Only staff see it, and lines can still be added.</summary>
    Draft,

    /// <summary>The merchant sees it and is expected to pay.</summary>
    Issued,

    /// <summary>Staff confirmed that the money arrived.</summary>
    Paid,

    /// <summary>Cancelled. It keeps its number.</summary>
    Void,
}
