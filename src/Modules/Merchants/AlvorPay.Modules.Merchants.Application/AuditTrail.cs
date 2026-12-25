using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Audit.Contracts;

namespace AlvorPay.Modules.Merchants.Application;

internal static class AuditTrail
{
    public static void Record(
        this IOutbox outbox,
        Actor actor,
        string action,
        string resourceType,
        Guid resourceId,
        Guid merchantId,
        DateTimeOffset now) =>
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
        });
}
