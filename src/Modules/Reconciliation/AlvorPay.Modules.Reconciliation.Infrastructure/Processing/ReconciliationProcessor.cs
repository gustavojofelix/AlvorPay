using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Reconciliation.Application;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Processing;

/// <summary>Compares one due batch: reserves it, reads the statement with no transaction open, saves the result.</summary>
public sealed class ReconciliationProcessor(IServiceScopeFactory scopeFactory, IProviderStatements statements)
{
    /// <returns>False when nothing was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        BatchWork? work = await RunAsync(handler => handler.BeginAsync(cancellationToken));
        if (work is null)
        {
            return false;
        }

        IReadOnlyList<MoneyRecord> succeeded =
            await RunAsync(handler => handler.ReadSucceededAsync(work, cancellationToken));
        IReadOnlyList<StatementLine>? lines = await statements.GetAsync(
            work.ProviderCode, work.From - BatchHandler.Margin, work.To + BatchHandler.Margin, cancellationToken);
        await RunAsync(async handler =>
        {
            await handler.CompleteAsync(work, succeeded, lines, cancellationToken);
            return true;
        });
        return true;
    }

    private async Task<T> RunAsync<T>(Func<BatchHandler, Task<T>> step)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Reconciliation");
        return await step(scope.ServiceProvider.GetRequiredService<BatchHandler>());
    }
}
