using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.ProviderContractTests;

/// <summary>Never answers and has no status query.</summary>
internal sealed class SlowProvider(TimeSpan timeout) : IPaymentProvider
{
    public string Code => "SLOW";

    public IReadOnlyCollection<string> SupportedMethods { get; } = ["EMOLA"];

    public TimeSpan Timeout => timeout;

    public async Task<ProviderResult> SubmitAsync(PaymentSubmission submission, CancellationToken cancellationToken)
    {
        await Task.Delay(System.Threading.Timeout.Infinite, cancellationToken);
        return ProviderResult.Unknown;
    }
}
