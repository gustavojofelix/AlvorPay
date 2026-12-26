using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Identity.Application.SignIn;
using AlvorPay.Modules.Identity.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Identity.Infrastructure.SignIn;

/// <summary>Looks up sessions in a scope of its own, because the tenant of the request is not known yet.</summary>
internal sealed class ScopedSessionAuthenticator(IServiceScopeFactory scopeFactory) : ISessionAuthenticator
{
    public async Task<AuthenticatedUser?> AuthenticateAsync(
        string sessionToken,
        CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Session lookup");
        return await scope.ServiceProvider.GetRequiredService<SessionAuthenticator>()
            .AuthenticateAsync(sessionToken, cancellationToken);
    }
}
