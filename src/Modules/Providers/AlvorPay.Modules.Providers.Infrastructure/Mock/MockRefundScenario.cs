namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>What the mock does with a refund, chosen by the last two digits of its amount in minor units.</summary>
public enum MockRefundScenario
{
    /// <summary>Any other digits: gives the money back at once.</summary>
    Success = 0,

    /// <summary>Confirms that it will not give the money back.</summary>
    Refused = 1,

    /// <summary>Accepts the refund, then reports success when asked.</summary>
    AcceptedThenSuccess = 2,

    /// <summary>Gives the money back, but the answer is lost.</summary>
    LostAnswer = 3,

    /// <summary>Never gives a clear answer.</summary>
    NeverKnown = 5,

    /// <summary>Reports a different amount from the one requested.</summary>
    WrongAmount = 6,
}
