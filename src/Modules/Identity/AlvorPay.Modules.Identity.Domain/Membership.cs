using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Identity.Domain;

/// <summary>Gives a user access to one merchant. A removed membership stays as history.</summary>
public sealed class Membership : IMerchantOwned
{
    private Membership(Guid id, Guid userId, Guid merchantId, MerchantRole role, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        MerchantId = merchantId;
        Role = role;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public Guid MerchantId { get; }

    public MerchantRole Role { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? RemovedAt { get; private set; }

    public bool IsActive => RemovedAt is null;

    public static Membership Create(Guid userId, Guid merchantId, MerchantRole role, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), userId, merchantId, role, now);

    /// <returns>False when the member already had the role.</returns>
    public bool ChangeRole(MerchantRole role)
    {
        if (Role == role)
        {
            return false;
        }

        Role = role;
        return true;
    }

    public void Remove(DateTimeOffset now) => RemovedAt ??= now;
}
