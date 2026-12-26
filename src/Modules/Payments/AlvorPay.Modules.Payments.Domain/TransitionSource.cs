namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What caused a status change.</summary>
public enum TransitionSource
{
    Api,
    Submission,
    StatusCheck,
    TimeLimit,

    /// <summary>The provider's answer to a request to stop the payment.</summary>
    Cancellation,

    /// <summary>A verified message from the provider.</summary>
    Callback,
}
