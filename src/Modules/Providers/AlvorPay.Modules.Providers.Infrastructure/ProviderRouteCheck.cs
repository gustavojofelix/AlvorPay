using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.Hosting;

namespace AlvorPay.Modules.Providers.Infrastructure;

/// <summary>Requesting the providers validates their routes, which is all this service is for.</summary>
internal sealed class ProviderRouteCheck : IHostedService
{
    public ProviderRouteCheck(IPaymentProviders providers) => ArgumentNullException.ThrowIfNull(providers);

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
