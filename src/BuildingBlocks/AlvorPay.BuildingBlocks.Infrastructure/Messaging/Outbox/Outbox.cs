using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;

/// <summary>Adds events to a module's context, so they are saved or rolled back with its changes.</summary>
public sealed class Outbox<TContext>(TContext context) : IOutbox
    where TContext : DbContext
{
    public void Add(IntegrationEvent integrationEvent)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        if (integrationEvent.Id == Guid.Empty)
        {
            throw new ArgumentException("The event needs an ID.", nameof(integrationEvent));
        }

        EventDescriptor descriptor = EventDescriptor.For(integrationEvent.GetType());
        context.Add(new OutboxMessage
        {
            Id = integrationEvent.Id,
            EventType = descriptor.Name,
            EventVersion = descriptor.Version,
            Payload = EventSerializer.Serialize(integrationEvent),
            OccurredAt = integrationEvent.OccurredAt.ToUniversalTime(),
            TraceParent = Activity.Current?.IdFormat == ActivityIdFormat.W3C ? Activity.Current.Id : null,
        });
    }
}
