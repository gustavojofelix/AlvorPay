namespace AlvorPay.Modules.Providers.Application;

/// <summary>Remembers whether providers answer. A fault here must never affect a payment.</summary>
public interface IProviderMonitor
{
    /// <param name="providerCode">The provider that was called.</param>
    /// <param name="hasAnswered">False for a timeout, a broken connection or any other fault.</param>
    Task RecordAsync(string providerCode, bool hasAnswered);
}
