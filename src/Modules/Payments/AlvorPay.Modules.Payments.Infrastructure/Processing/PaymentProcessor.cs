using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Processing;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>
/// Moves one due payment forward: saves the intention, calls the provider with no transaction open, then
/// saves the result (ADR-011).
/// </summary>
public sealed class PaymentProcessor(
    IServiceScopeFactory scopeFactory,
    IPaymentProviders providers,
    PaymentsTelemetry telemetry)
{
    private const int MaxSaveAttempts = 5;

    /// <returns>False when no payment was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        PaymentWork? work = await BeginAsync(cancellationToken);
        if (work is null)
        {
            return false;
        }

        if (work.Type != PaymentWorkType.None)
        {
            using Activity? activity =
                PaymentsTelemetry.ActivitySource.StartActivity($"payment {work.Type}", ActivityKind.Client);
            activity?.SetTag("alvorpay.payment_id", work.PaymentId);
            ProviderResult result = await CallProviderAsync(work, cancellationToken);
            telemetry.RecordProviderResult(
                work.ProviderCode, work.Type.ToString(), result.Outcome.ToString());

            // The provider has answered, so record it even if the host is stopping.
            await RecordAsync(work, result, CancellationToken.None);
        }

        return true;
    }

    /// <summary>Step 1: saves what is about to happen.</summary>
    public async Task<PaymentWork?> BeginAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Find a due payment");
        return await scope.ServiceProvider.GetRequiredService<BeginPaymentWorkHandler>()
            .HandleAsync(Activity.Current?.TraceId.ToString(), cancellationToken);
    }

    /// <summary>Step 2: calls the provider.</summary>
    public Task<ProviderResult> CallProviderAsync(PaymentWork work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        return work.Type switch
        {
            PaymentWorkType.Submit =>
                providers.SubmitAsync(work.ProviderCode, work.Submission, cancellationToken),
            PaymentWorkType.CheckStatus =>
                providers.QueryStatusAsync(work.ProviderCode, work.Submission.Reference, cancellationToken),
            PaymentWorkType.Cancel =>
                providers.CancelAsync(work.ProviderCode, work.Submission.Reference, cancellationToken),
            _ => throw new ArgumentException("There is nothing to ask the provider.", nameof(work)),
        };
    }

    /// <summary>Step 3: saves the result, deciding again if the payment changed in the meantime.</summary>
    public async Task RecordAsync(PaymentWork work, ProviderResult result, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        bool isSharedReference = false;
        for (int attempt = 0; attempt < MaxSaveAttempts; attempt++)
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<TenantContext>().UseMerchant(work.MerchantId);
            RecordProviderResultHandler handler =
                scope.ServiceProvider.GetRequiredService<RecordProviderResultHandler>();
            string? traceId = Activity.Current?.TraceId.ToString();
            SaveOutcome saved = isSharedReference
                ? await handler.RefuseSharedReferenceAsync(work, result, traceId, cancellationToken)
                : await handler.HandleAsync(work, result, traceId, cancellationToken);
            if (saved == SaveOutcome.Saved)
            {
                return;
            }

            isSharedReference |= saved == SaveOutcome.DuplicateProviderReference;
        }

        // The reservation ends after a while, and a status check then asks the provider again.
        throw new InvalidOperationException($"The provider result for payment {work.PaymentId} was not saved.");
    }
}
