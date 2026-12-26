namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What a piece of evidence says about a payment.</summary>
public enum PaymentOutcome
{
    /// <summary>Money may or may not have moved.</summary>
    Unknown,
    Accepted,
    CustomerActionNeeded,
    Succeeded,
    Failed,
    Expired,
    Cancelled,
}
