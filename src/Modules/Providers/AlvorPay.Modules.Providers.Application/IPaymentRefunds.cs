using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Implemented only by adapters whose provider is verified to give money back.</summary>
public interface IPaymentRefunds
{
    /// <summary>Whether a refund may be smaller than the payment.</summary>
    bool SupportsPartialRefunds { get; }

    /// <summary>Never retries on its own.</summary>
    Task<ProviderResult> RefundAsync(RefundSubmission submission, CancellationToken cancellationToken);

    Task<ProviderResult> QueryRefundAsync(string reference, CancellationToken cancellationToken);
}
