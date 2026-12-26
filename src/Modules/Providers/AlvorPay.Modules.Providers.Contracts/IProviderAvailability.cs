namespace AlvorPay.Modules.Providers.Contracts;

public interface IProviderAvailability
{
    /// <returns>False while Alvor staff have turned the provider off for new payments.</returns>
    Task<bool> IsAvailableAsync(string providerCode, CancellationToken cancellationToken);
}
