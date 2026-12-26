namespace AlvorPay.Modules.Payments.Domain;

public enum RefundStatus
{
    /// <summary>Waiting to be sent to the provider.</summary>
    Pending,

    /// <summary>Sent. The outcome is not known.</summary>
    Processing,

    /// <summary>The provider confirms that the customer got the money back.</summary>
    Succeeded,

    /// <summary>The provider confirms that no money was given back.</summary>
    Failed,
}
