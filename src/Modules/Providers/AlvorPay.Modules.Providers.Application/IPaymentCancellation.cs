using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Implemented only by adapters whose provider can stop a collection that is waiting for the customer.</summary>
public interface IPaymentCancellation
{
    /// <summary>
    /// Asks the provider to stop. The result describes the payment afterwards, so it can also be succeeded
    /// when the customer was faster.
    /// </summary>
    Task<ProviderResult> CancelAsync(string reference, CancellationToken cancellationToken);
}
