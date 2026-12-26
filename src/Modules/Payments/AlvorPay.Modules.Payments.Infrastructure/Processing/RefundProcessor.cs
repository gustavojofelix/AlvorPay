using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Moves one due refund forward in the same three steps as <see cref="PaymentProcessor"/>.</summary>
public sealed class RefundProcessor(
    IServiceScopeFactory scopeFactory,
    IPaymentProviders providers,
    PaymentsTelemetry telemetry)
{
    private const int MaxSaveAttempts = 5;

    /// <returns>False when no refund was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        RefundWork? work = await BeginAsync(cancellationToken);
        if (work is null)
        {
            return false;
        }

        if (work.Type != PaymentWorkType.None)
        {
            using Activity? activity =
                PaymentsTelemetry.ActivitySource.StartActivity($"refund {work.Type}", ActivityKind.Client);
            activity?.SetTag("alvorpay.refund_id", work.RefundId);
            ProviderResult result = work.Type == PaymentWorkType.Submit
                ? await providers.RefundAsync(work.ProviderCode, work.Submission, cancellationToken)
                : await providers.QueryRefundAsync(
                    work.ProviderCode, work.Submission.Reference, cancellationToken);
            telemetry.RecordProviderResult(work.ProviderCode, $"Refund{work.Type}", result.Outcome.ToString());

            // The provider has answered, so record it even if the host is stopping.
            await RecordAsync(work, result, CancellationToken.None);
        }

        return true;
    }

    /// <summary>Saves what is about to happen. Public so that tests can stop here, as a crash would.</summary>
    public async Task<RefundWork?> BeginAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Find a due refund");
        return await scope.ServiceProvider.GetRequiredService<RefundWorkHandler>()
            .BeginAsync(Activity.Current?.TraceId.ToString(), cancellationToken);
    }

    private async Task RecordAsync(RefundWork work, ProviderResult result, CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < MaxSaveAttempts; attempt++)
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<TenantContext>().UseMerchant(work.MerchantId);
            SaveOutcome saved = await scope.ServiceProvider.GetRequiredService<RefundWorkHandler>()
                .RecordAsync(work, result, Activity.Current?.TraceId.ToString(), cancellationToken);
            if (saved == SaveOutcome.Saved)
            {
                return;
            }
        }

        // The reservation ends after a while, and a status check then asks the provider again.
        throw new InvalidOperationException($"The provider result for refund {work.RefundId} was not saved.");
    }
}
