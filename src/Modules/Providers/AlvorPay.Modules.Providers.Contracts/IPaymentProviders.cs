namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>
/// The only way other modules reach a provider. Calls never throw for a provider fault: anything unclear is
/// reported as <see cref="ProviderOutcome.Unknown"/>.
/// </summary>
public interface IPaymentProviders
{
    /// <summary>No call to a provider lasts longer than this.</summary>
    static TimeSpan MaxTimeout { get; } = TimeSpan.FromMinutes(1);

    /// <summary>Finds the provider configured for a payment method, or null when there is none.</summary>
    ProviderDescription? FindForMethod(string method);

    /// <summary>Finds a provider by its code, or null when this deployment does not have it.</summary>
    ProviderDescription? Find(string providerCode);

    /// <summary>
    /// Asks the provider to collect a payment. Call it at most once for each reference, because repeating it
    /// could charge the customer twice.
    /// </summary>
    Task<ProviderResult> SubmitAsync(
        string providerCode,
        PaymentSubmission submission,
        CancellationToken cancellationToken);

    /// <summary>Asks what happened to a submission. Unknown when the provider cannot answer.</summary>
    Task<ProviderResult> QueryStatusAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken);

    /// <summary>
    /// Asks the provider to stop a payment. The result describes the payment afterwards. Unknown when the
    /// provider cannot do this.
    /// </summary>
    Task<ProviderResult> CancelAsync(string providerCode, string reference, CancellationToken cancellationToken);

    /// <summary>
    /// Asks the provider to give money back. Call it at most once for each reference, because repeating it
    /// could give the money back twice.
    /// </summary>
    Task<ProviderResult> RefundAsync(
        string providerCode,
        RefundSubmission submission,
        CancellationToken cancellationToken);

    /// <summary>Asks what happened to a refund. Unknown when the provider cannot answer.</summary>
    Task<ProviderResult> QueryRefundAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken);

    /// <returns>Null unless the message is proven to come from the provider.</returns>
    VerifiedCallback? ReadCallback(string providerCode, ProviderCallback callback);
}
