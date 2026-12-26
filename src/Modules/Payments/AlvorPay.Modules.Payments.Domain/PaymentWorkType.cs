namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What to do next for a payment that is due.</summary>
public enum PaymentWorkType
{
    None,

    /// <summary>Submit the attempt that was just recorded. It has never been sent.</summary>
    Submit,

    /// <summary>Ask the provider what happened. The attempt may already have been sent.</summary>
    CheckStatus,

    /// <summary>Ask the provider to stop the payment. The customer may be faster.</summary>
    Cancel,
}
