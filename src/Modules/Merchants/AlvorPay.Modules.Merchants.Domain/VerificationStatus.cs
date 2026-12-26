namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>How far Alvor is with checking who the merchant is. Live payments need a verified merchant.</summary>
public enum VerificationStatus
{
    NotSubmitted,
    Submitted,
    Verified,

    /// <summary>The merchant can correct the details and submit them again.</summary>
    Rejected,
}
