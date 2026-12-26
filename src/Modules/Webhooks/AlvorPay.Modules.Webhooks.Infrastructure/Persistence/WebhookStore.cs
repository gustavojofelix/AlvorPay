using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Webhooks.Application;
using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

internal sealed class WebhookStore(WebhooksDbContext context, Outbox<WebhooksDbContext> outbox) : IWebhookStore
{
    public IOutbox Outbox => outbox;

    public Task<WebhookEndpoint?> FindEndpointAsync(Guid endpointId, CancellationToken cancellationToken) =>
        context.Endpoints.Include(endpoint => endpoint.Secrets)
            .SingleOrDefaultAsync(endpoint => endpoint.Id == endpointId, cancellationToken);

    public Task<WebhookEndpoint?> FindActiveEndpointAsync(Guid applicationId, CancellationToken cancellationToken) =>
        context.Endpoints.SingleOrDefaultAsync(
            endpoint => endpoint.ApplicationId == applicationId && endpoint.RemovedAt == null, cancellationToken);

    public Task<WebhookDelivery?> FindDeliveryAsync(Guid deliveryId, CancellationToken cancellationToken) =>
        context.Deliveries.Include(delivery => delivery.Attempts)
            .SingleOrDefaultAsync(delivery => delivery.Id == deliveryId, cancellationToken);

    public async Task<WebhookDelivery?> LockDueDeliveryAsync(
        int maxPerEndpoint,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        await context.Database.BeginTransactionAsync(cancellationToken);

        // Two workers can count at the same moment and exceed the limit slightly, which does no harm.
        List<Guid> due = await context.Database
            .SqlQuery<Guid>(
                $"""
                SELECT due.id AS "Value" FROM webhooks.webhook_deliveries due
                WHERE due.next_attempt_at <= {now}
                    AND (
                        SELECT count(*) FROM webhooks.webhook_deliveries busy
                        WHERE busy.endpoint_id = due.endpoint_id AND busy.leased_until > {now}
                    ) < {maxPerEndpoint}
                    AND NOT EXISTS (
                        SELECT 1 FROM webhooks.webhook_endpoints paused
                        WHERE paused.id = due.endpoint_id
                            AND paused.paused_at IS NOT NULL AND paused.removed_at IS NULL
                    )
                ORDER BY due.next_attempt_at
                LIMIT 1
                FOR UPDATE OF due SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);
        return due.Count == 0 ? null : await FindDeliveryAsync(due[0], cancellationToken);
    }

    public void Add(WebhookEndpoint endpoint) => context.Add(endpoint);

    public void Add(WebhookDelivery delivery) => context.Add(delivery);

    public async Task<Result> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(WebhookErrors.ConcurrentChange);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: WebhookEndpointConfiguration.ActiveIndex,
        })
        {
            return Result.Failure(WebhookErrors.AlreadyRegistered);
        }

        if (context.Database.CurrentTransaction is { } transaction)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }
}
