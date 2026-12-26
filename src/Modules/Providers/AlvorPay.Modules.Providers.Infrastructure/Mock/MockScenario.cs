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

    /// <summary>Waits for the customer, then reports success with a callback.</summary>
    Callback = 8,

    /// <summary>The same, but the callback arrives three times.</summary>
    RepeatedCallback = 9,

    /// <summary>The callback has a wrong signature, so only a status query finds the result.</summary>
    ForgedCallback = 10,

    /// <summary>Collects the money at once, but leaves it out of the statement.</summary>
    MissingInStatement = 11,

    /// <summary>Collects the money at once and lists it twice in the statement.</summary>
    RepeatedInStatement = 12,

    /// <summary>Collects the money at once and lists another amount in the statement.</summary>
    WrongAmountInStatement = 13,

    /// <summary>Collects the money at once and lists it under a reference that AlvorPay never sent.</summary>
    WrongReferenceInStatement = 14,
}
