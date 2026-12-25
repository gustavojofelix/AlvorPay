using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Providers.Application;

/// <summary>Routes calls to adapters and turns every fault into an unknown outcome.</summary>
public sealed partial class PaymentProviders : IPaymentProviders
{
    private readonly Dictionary<string, IPaymentProvider> _byCode;
    private readonly Dictionary<string, IPaymentProvider> _byMethod = [];
    private readonly ILogger<PaymentProviders> _logger;

    /// <param name="providers">Every enabled adapter.</param>
    /// <param name="routes">Payment method to provider code.</param>
    /// <param name="logger">Receives provider faults.</param>
    /// <exception cref="InvalidOperationException">A route names a provider that cannot serve it.</exception>
    public PaymentProviders(
        IEnumerable<IPaymentProvider> providers,
        IReadOnlyDictionary<string, string> routes,
        ILogger<PaymentProviders> logger)
    {
        ArgumentNullException.ThrowIfNull(routes);
        _logger = logger;
        _byCode = providers.ToDictionary(provider => provider.Code);
        foreach (IPaymentProvider provider in _byCode.Values)
        {
            if (provider.Timeout <= TimeSpan.Zero || provider.Timeout > IPaymentProviders.MaxTimeout)
            {
                throw new InvalidOperationException(
                    $"The timeout of {provider.Code} must be at most {IPaymentProviders.MaxTimeout}.");
            }
        }

        foreach ((string method, string code) in routes)
        {
            if (!_byCode.TryGetValue(code, out IPaymentProvider? provider))
            {
                throw new InvalidOperationException($"{method} is routed to {code}, which is not enabled.");
            }

            if (!provider.SupportedMethods.Contains(method))
            {
                throw new InvalidOperationException($"{method} is routed to {code}, which does not support it.");
            }

            _byMethod.Add(method, provider);
        }
    }

    public ProviderDescription? FindForMethod(string method) =>
        _byMethod.TryGetValue(method, out IPaymentProvider? provider)
            ? new ProviderDescription(
                provider.Code,
                new ProviderCapabilities(StatusQuery: provider is IPaymentStatusQuery))
            : null;

    public Task<ProviderResult> SubmitAsync(
        string providerCode,
        PaymentSubmission submission,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);
        return CallAsync(
            providerCode,
            submission.Reference,
            (provider, token) => provider.SubmitAsync(submission, token),
            cancellationToken);
    }

    public Task<ProviderResult> QueryStatusAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) =>
        CallAsync(
            providerCode,
            reference,
            (provider, token) => provider is IPaymentStatusQuery query
                ? query.QueryStatusAsync(reference, token)
                : Task.FromResult(ProviderResult.Unknown),
            cancellationToken);

    private async Task<ProviderResult> CallAsync(
        string providerCode,
        string reference,
        Func<IPaymentProvider, CancellationToken, Task<ProviderResult>> call,
        CancellationToken cancellationToken)
    {
        if (!_byCode.TryGetValue(providerCode, out IPaymentProvider? provider))
        {
            // The provider was disabled after the payment was created. The payment still needs an answer.
            LogMissing(_logger, providerCode, reference);
            return ProviderResult.Unknown;
        }

        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(provider.Timeout);
        try
        {
            return await call(provider, timeout.Token);
        }
#pragma warning disable CA1031 // Whatever went wrong, the money may have moved, so the outcome is unknown.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogFault(_logger, exception, providerCode, reference);
            return ProviderResult.Unknown;
        }
#pragma warning restore CA1031
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "The call to {Provider} for {Reference} did not complete; its outcome is unknown")]
    private static partial void LogFault(ILogger logger, Exception exception, string provider, string reference);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Provider {Provider} is not enabled, so {Reference} cannot be checked")]
    private static partial void LogMissing(ILogger logger, string provider, string reference);
}
