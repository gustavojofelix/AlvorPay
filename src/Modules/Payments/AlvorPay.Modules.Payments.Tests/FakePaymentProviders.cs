using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Tests;

/// <summary>Offers M-Pesa only. Handlers must never call a provider, so calls fail the test.</summary>
internal sealed class FakePaymentProviders : IPaymentProviders, IProviderAvailability
{
    public bool IsAvailable { get; set; } = true;

    public ProviderCapabilities Capabilities { get; set; } =
        new(StatusQuery: true, Cancellation: true, FullRefund: true, PartialRefund: true);

    public Task<bool> IsAvailableAsync(string providerCode, CancellationToken cancellationToken) =>
        Task.FromResult(IsAvailable);

    public ProviderDescription? FindForMethod(string method) => method == "MPESA" ? Find("TEST") : null;

    public ProviderDescription? Find(string providerCode) => new("TEST", Capabilities);

    public Task<ProviderResult> SubmitAsync(
        string providerCode,
        PaymentSubmission submission,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<ProviderResult> QueryStatusAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<ProviderResult> CancelAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<ProviderResult> RefundAsync(
        string providerCode,
        RefundSubmission submission,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<ProviderResult> QueryRefundAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) => throw new NotSupportedException();

    public VerifiedCallback? ReadCallback(string providerCode, ProviderCallback callback) =>
        throw new NotSupportedException();
}
