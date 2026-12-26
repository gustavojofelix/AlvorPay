using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.Access;

/// <summary>Changes and removes the members of a merchant.</summary>
public sealed class MemberAdministration(IIdentityStore store, TimeProvider timeProvider)
{
    /// <param name="actingRole">The role of the member who acts, or null when Alvor staff do.</param>
    public async Task<Result> ChangeRoleAsync(
        Guid merchantId,
        Guid userId,
        MerchantRole role,
        MerchantRole? actingRole,
        Actor actor,
        CancellationToken cancellationToken)
    {
        await store.LockAccessAsync(merchantId, cancellationToken);
        Membership? membership = await store.FindMembershipAsync(userId, merchantId, cancellationToken);
        if (membership is null)
        {
            return Result.Failure(IdentityErrors.MemberNotFound);
        }

        bool concernsOwner = membership.Role == MerchantRole.Owner || role == MerchantRole.Owner;
        if (concernsOwner && actingRole is not null and not MerchantRole.Owner)
        {
            return Result.Failure(IdentityErrors.OwnerRequired);
        }

        if (membership.Role == MerchantRole.Owner && role != MerchantRole.Owner
            && await store.CountOwnersAsync(merchantId, cancellationToken) == 1)
        {
            return Result.Failure(IdentityErrors.LastOwner);
        }

        if (!membership.ChangeRole(role))
        {
            return Result.Success();
        }

        store.Outbox.Record(
            actor,
            "member.role-changed",
            "user",
            userId,
            merchantId,
            timeProvider.GetUtcNow(),
            InvitationHandler.Details("role", role.ToString()));
        return await store.SaveAsync(cancellationToken);
    }

    /// <param name="actingRole">The role of the member who acts, or null when Alvor staff do.</param>
    public async Task<Result> RemoveAsync(
        Guid merchantId,
        Guid userId,
        MerchantRole? actingRole,
        Actor actor,
        CancellationToken cancellationToken)
    {
        await store.LockAccessAsync(merchantId, cancellationToken);
        Membership? membership = await store.FindMembershipAsync(userId, merchantId, cancellationToken);
        if (membership is null)
        {
            return Result.Failure(IdentityErrors.MemberNotFound);
        }

        if (membership.Role == MerchantRole.Owner)
        {
            if (actingRole is not null and not MerchantRole.Owner)
            {
                return Result.Failure(IdentityErrors.OwnerRequired);
            }

            if (await store.CountOwnersAsync(merchantId, cancellationToken) == 1)
            {
                return Result.Failure(IdentityErrors.LastOwner);
            }
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        membership.Remove(now);
        store.Outbox.Record(actor, "member.removed", "user", userId, merchantId, now);
        return await store.SaveAsync(cancellationToken);
    }
}
