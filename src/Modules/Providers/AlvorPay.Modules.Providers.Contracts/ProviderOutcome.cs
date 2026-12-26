namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>What a provider's answer means, in terms that do not depend on the provider.</summary>
public enum ProviderOutcome
{
    /// <summary>
    /// Nobody knows whether money moved: a timeout, a broken connection or an unrecognised answer.
    /// It is the first value so that a forgotten assignment is never mistaken for a result.
    /// </summary>
    Unknown,

    /// <summary>Received, but not finished.</summary>
    Accepted,

    /// <summary>The customer still has to act.</summary>
    CustomerActionNeeded,

    /// <summary>The provider confirms that the money was collected.</summary>
    Succeeded,

    /// <summary>The provider confirms that no money was or will be collected.</summary>
    Failed,

    /// <summary>The provider confirms that the customer did not pay in time and no longer can.</summary>
    Expired,

    /// <summary>The provider confirms that the payment was stopped and that no money moved.</summary>
    Cancelled,
}
