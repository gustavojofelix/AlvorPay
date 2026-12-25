using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;

/// <summary>Runs a handler at most once for each event, in one transaction with the inbox record.</summary>
public sealed class InboxProcessor<TContext, TEvent, THandler>(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider)
    where TContext : DbContext
    where TEvent : IntegrationEvent
    where THandler : class, IIntegrationEventHandler<TEvent>
{
    /// <returns>False when the consumer had already processed the event.</returns>
    public async Task<bool> ProcessAsync(string consumer, TEvent integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        SetTenant(scope.ServiceProvider.GetRequiredService<TenantContext>(), integrationEvent);
        TContext context = scope.ServiceProvider.GetRequiredService<TContext>();
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        // Inserting first makes a simultaneous duplicate wait here until this transaction ends.
        if (!await TryRecordAsync(context, consumer, integrationEvent.Id, cancellationToken))
        {
            return false;
        }

        THandler handler = scope.ServiceProvider.GetRequiredService<THandler>();
        await handler.HandleAsync(integrationEvent, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private static void SetTenant(TenantContext tenant, TEvent integrationEvent)
    {
        if (integrationEvent.MerchantId is { } merchantId)
        {
            tenant.UseMerchant(merchantId);
        }
        else
        {
            tenant.UsePlatform($"Event {typeof(TEvent).Name} without a merchant");
        }
    }

    private async Task<bool> TryRecordAsync(
        TContext context,
        string consumer,
        Guid messageId,
        CancellationToken cancellationToken)
    {
        IEntityType entityType = context.Model.FindEntityType(typeof(InboxMessage))
            ?? throw new InvalidOperationException(
                $"{typeof(TContext).Name} does not call {nameof(MessagingModelBuilderExtensions.AddMessagingTables)}.");
        string table = context.GetService<ISqlGenerationHelper>()
            .DelimitIdentifier(entityType.GetTableName()!, entityType.GetSchema());

        // Only the quoted table name from the EF Core model is interpolated; values are parameters.
        string sql =
            $$"""
            INSERT INTO {{table}} (consumer, message_id, processed_at) VALUES ({0}, {1}, {2})
            ON CONFLICT DO NOTHING
            """;
        int inserted = await context.Database.ExecuteSqlRawAsync(
            sql,
            [consumer, messageId, timeProvider.GetUtcNow()],
            cancellationToken);
        return inserted == 1;
    }
}
