namespace AlvorPay.Modules.Payments.Domain;

/// <summary>Why a person has to look at a payment.</summary>
public enum ReviewReason
{
    /// <summary>Its outcome is still unknown after many checks.</summary>
    OutcomeUnknown,

    /// <summary>The provider collected a different amount or currency.</summary>
    AmountMismatch,

    /// <summary>The provider gave a different reference from before, or one that belongs to another payment.</summary>
    ReferenceMismatch,

    /// <summary>The provider contradicts a final status. The customer may have been charged.</summary>
    ContradictsFinalStatus,

    /// <summary>The outcome of a refund is still unknown after many checks.</summary>
    RefundOutcomeUnknown,

    /// <summary>The provider gave back a different amount from the one requested.</summary>
    RefundAmountMismatch,
}
