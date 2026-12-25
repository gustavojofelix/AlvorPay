using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Implemented only by adapters whose provider can report the status of a submission.</summary>
public interface IPaymentStatusQuery
{
    /// <summary>
    /// If the provider does not know the reference, return failed only when its documentation says that the
    /// submission can no longer arrive.
    /// </summary>
    Task<ProviderResult> QueryStatusAsync(string reference, CancellationToken cancellationToken);
}
