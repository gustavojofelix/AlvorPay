using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Sending;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Processing;

/// <summary>Makes one delivery attempt: saves the intention, sends with no transaction open, saves the result.</summary>
public sealed class WebhookProcessor(
    IServiceScopeFactory scopeFactory,
    WebhookSender sender,
    WebhooksTelemetry telemetry)
{
    private const int MaxSaveAttempts = 5;

    /// <returns>False when nothing was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
    {
        (bool isBusy, DeliveryWork? work) = await BeginAsync(cancellationToken);
        if (work is not null)
        {
            AttemptResult result = await sender.SendAsync(work, cancellationToken);
            telemetry.RecordAttempt(result.IsSuccess);
            await RecordAsync(work, result, CancellationToken.None);
        }

        return isBusy;
    }

    public async Task<(bool IsBusy, DeliveryWork? Work)> BeginAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Find a due webhook");
        return await scope.ServiceProvider.GetRequiredService<DeliveryHandler>().BeginAsync(cancellationToken);
    }

    private async Task RecordAsync(DeliveryWork work, AttemptResult result, CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < MaxSaveAttempts; attempt++)
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<TenantContext>().UseMerchant(work.MerchantId);
            Result saved = await scope.ServiceProvider.GetRequiredService<DeliveryHandler>()
                .RecordAsync(work, result, cancellationToken);
            if (saved.IsSuccess)
            {
                return;
            }
        }

        // The reservation ends after a while, and the webhook is then sent again.
        throw new InvalidOperationException($"The result of delivery {work.DeliveryId} was not saved.");
    }
}
