namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>What the mock provider does, chosen by the last three digits of the phone number.</summary>
public enum MockScenario
{
    /// <summary>Any other digits: collects the money at once.</summary>
    Success = 0,

    /// <summary>Confirms that the customer has too little money.</summary>
    InsufficientFunds = 1,

    /// <summary>Accepts the payment, then reports success when asked.</summary>
    AcceptedThenSuccess = 2,

    /// <summary>Collects the money, but the answer is lost.</summary>
    LostAnswerAfterCollecting = 3,

    /// <summary>The request never arrives, which a status query confirms.</summary>
    LostRequest = 4,

    /// <summary>Never gives a clear answer.</summary>
    NeverKnown = 5,

    /// <summary>Reports a different amount from the one requested.</summary>
    WrongAmount = 6,

    /// <summary>Waits for a customer who never responds.</summary>
    CustomerDoesNotRespond = 7,
}
