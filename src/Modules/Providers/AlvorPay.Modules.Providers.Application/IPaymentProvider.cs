using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>
/// An adapter for one provider. Report an outcome as failed only when the provider confirms that no money
/// moved; anything else is unknown. Optional operations have their own interfaces.
/// </summary>
public interface IPaymentProvider
{
    /// <summary>Stored with payments, so it must never change.</summary>
    string Code { get; }

    IReadOnlyCollection<string> SupportedMethods { get; }

    /// <summary>How long to wait for an answer before treating the outcome as unknown.</summary>
    TimeSpan Timeout { get; }

    /// <summary>Never retries on its own.</summary>
    Task<ProviderResult> SubmitAsync(PaymentSubmission submission, CancellationToken cancellationToken);
}
