using System.Text.Json;
using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Audit.Contracts;

namespace AlvorPay.Modules.Audit.Infrastructure;

internal sealed class RecordAdministrativeAction(AuditDbContext context, TimeProvider timeProvider)
    : IIntegrationEventHandler<AdministrativeActionPerformed>
{
    public Task HandleAsync(AdministrativeActionPerformed integrationEvent, CancellationToken cancellationToken)
    {
        // The caller saves the entry together with the inbox record.
        context.Entries.Add(new AuditEntry
        {
            Id = integrationEvent.Id,
            OccurredAt = integrationEvent.OccurredAt.ToUniversalTime(),
            RecordedAt = timeProvider.GetUtcNow(),
            MerchantId = integrationEvent.MerchantId,
            Actor = integrationEvent.Actor,
            Origin = integrationEvent.Origin,
            Action = integrationEvent.Action,
            ResourceType = integrationEvent.ResourceType,
            ResourceId = integrationEvent.ResourceId,
            IpAddress = integrationEvent.IpAddress,
            CorrelationId = integrationEvent.CorrelationId,
            Details = integrationEvent.Details is null
                ? null
                : JsonSerializer.Serialize(integrationEvent.Details),
        });
        return Task.CompletedTask;
    }
}
