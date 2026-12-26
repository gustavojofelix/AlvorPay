using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Merchants.Application;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AlvorPay.Modules.Merchants.Infrastructure;

/// <summary>
/// Looks up a key in a scope of its own. The merchant is unknown until the key is found, so the lookup
/// must cross merchants, and that permission must not reach the request that follows.
/// </summary>
internal sealed class ScopedApplicationAuthenticator(
    IServiceScopeFactory scopeFactory,
    IOptions<ApiCredentialOptions> options,
    TimeProvider timeProvider) : IApplicationAuthenticator
{
    public async Task<AuthenticatedApplication?> AuthenticateAsync(
        string apiKey,
        CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("API key lookup");
        ApplicationAuthenticator authenticator = new(
            scope.ServiceProvider.GetRequiredService<IMerchantStore>(),
            options.Value.Environment!.Value,
            timeProvider);
        return await authenticator.AuthenticateAsync(apiKey, cancellationToken);
    }
}
