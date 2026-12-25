using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Providers.Infrastructure;

public static class ProvidersModule
{
    /// <exception cref="InvalidOperationException">The mock provider is enabled where real money moves.</exception>
    public static IServiceCollection AddProvidersModule(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ProvidersOptions options = new();
        configuration.GetSection(ProvidersOptions.SectionName).Bind(options);
        if (options.EnableMock)
        {
            bool acceptsLiveKeys = string.Equals(
                configuration["ApiCredentials:Environment"], "Live", StringComparison.OrdinalIgnoreCase);
            if (environment.IsProduction() || acceptsLiveKeys)
            {
                throw new InvalidOperationException(
                    "The mock provider reports payments that never happened, so it cannot run in production.");
            }

            services.AddSingleton<MockPaymentProvider>();
            services.AddSingleton<IPaymentProvider>(provider => provider.GetRequiredService<MockPaymentProvider>());
        }

        services.AddSingleton<IPaymentProviders>(provider => new PaymentProviders(
            provider.GetServices<IPaymentProvider>(),
            options.Routes.Where(route => route.Value.Length > 0).ToDictionary(),
            provider.GetRequiredService<ILogger<PaymentProviders>>()));

        // Creates the routes at start-up, so a wrong one stops the host instead of failing a payment.
        services.AddHostedService<ProviderRouteCheck>();
        return services;
    }
}
