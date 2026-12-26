using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application;

internal static class ProviderEvidence
{
    /// <summary>Anything new or unrecognised is unknown, which is never treated as a failure.</summary>
    public static PaymentOutcome Translate(ProviderOutcome outcome) => outcome switch
    {
        ProviderOutcome.Accepted => PaymentOutcome.Accepted,
        ProviderOutcome.CustomerActionNeeded => PaymentOutcome.CustomerActionNeeded,
        ProviderOutcome.Succeeded => PaymentOutcome.Succeeded,
        ProviderOutcome.Failed => PaymentOutcome.Failed,
        ProviderOutcome.Expired => PaymentOutcome.Expired,
        ProviderOutcome.Cancelled => PaymentOutcome.Cancelled,
        _ => PaymentOutcome.Unknown,
    };
}
