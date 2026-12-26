using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Payments.Application.Callbacks;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Applies verified callbacks in a scope of their own, because a provider belongs to no merchant.</summary>
public sealed class ProviderCallbackReceiver(IServiceScopeFactory scopeFactory)
{
    private const int MaxSaveAttempts = 5;

    public async Task<Result> ApplyAsync(
        string providerCode,
        VerifiedCallback callback,
        CancellationToken cancellationToken)
    {
        Result result = Result.Failure(PaymentErrors.ConcurrentChange);
        for (int attempt = 0; attempt < MaxSaveAttempts; attempt++)
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Provider callback");
            result = await scope.ServiceProvider.GetRequiredService<ApplyCallbackHandler>()
                .HandleAsync(providerCode, callback, Activity.Current?.TraceId.ToString(), cancellationToken);
            if (result.IsSuccess || result.Error != PaymentErrors.ConcurrentChange)
            {
                return result;
            }
        }

        return result;
    }
}
