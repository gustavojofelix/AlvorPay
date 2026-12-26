using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.Modules.Audit.Contracts;

public static class AuditTrail
{
    /// <summary>Queues the audit record of an action. Save it together with the action.</summary>
    public static void Record(
        this IOutbox outbox,
        Actor actor,
        string action,
        string resourceType,
        Guid resourceId,
        Guid? merchantId,
        DateTimeOffset now,
        IReadOnlyDictionary<string, string>? details = null)
    {
        ArgumentNullException.ThrowIfNull(outbox);
        ArgumentNullException.ThrowIfNull(actor);
        outbox.Add(new AdministrativeActionPerformed
        {
            Id = Guid.CreateVersion7(now),
            OccurredAt = now,
            MerchantId = merchantId,
            Actor = actor.Name,
            Origin = actor.Origin,
            Action = action,
            ResourceType = resourceType,
            ResourceId = resourceId,
            IpAddress = actor.IpAddress,
            CorrelationId = Activity.Current?.TraceId.ToString(),
            Details = details,
        });
    }
}
