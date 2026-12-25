using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Tests;

/// <summary>Offers M-Pesa only. Handlers must never call a provider, so calls fail the test.</summary>
internal sealed class FakePaymentProviders : IPaymentProviders
{
    public ProviderDescription? FindForMethod(string method) =>
        method == "MPESA" ? new ProviderDescription("TEST", new ProviderCapabilities(StatusQuery: true)) : null;

    public Task<ProviderResult> SubmitAsync(
        string providerCode,
        PaymentSubmission submission,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<ProviderResult> QueryStatusAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) => throw new NotSupportedException();
}
