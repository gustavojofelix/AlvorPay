using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.Access;

/// <summary>What platform administrators do with accounts.</summary>
public sealed class UserAdministration(IIdentityStore store, TimeProvider timeProvider)
{
    /// <param name="actingUserId">The administrator, or null for the admin program.</param>
    public Task<Result> SetActiveAsync(
        Guid userId,
        bool isActive,
        Guid? actingUserId,
        Actor actor,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            userId,
            actingUserId,
            losesAdministration: !isActive,
            endsSessions: !isActive,
            (user, now) => user.SetActive(isActive, now),
            isActive ? "user.enabled" : "user.disabled",
            details: null,
            actor,
            cancellationToken);

    /// <summary>Changes the staff role, or removes it when <paramref name="role"/> is null.</summary>
    public Task<Result> ChangeStaffRoleAsync(
        Guid userId,
        StaffRole? role,
        Guid? actingUserId,
        Actor actor,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            userId,
            actingUserId,
            losesAdministration: role != StaffRole.Administrator,
            endsSessions: false,
            (user, now) =>
            {
                bool isChange = user.StaffRole != role;
                user.ChangeStaffRole(role, now);
                return isChange;
            },
            "staff.role-changed",
            InvitationHandler.Details("role", role?.ToString() ?? "none"),
            actor,
            cancellationToken);

    /// <summary>For someone who lost the authenticator app and the recovery codes.</summary>
    public Task<Result> ResetSecondFactorAsync(
        Guid userId,
        Guid? actingUserId,
        Actor actor,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            userId,
            actingUserId,
            losesAdministration: false,
            endsSessions: true,
            (user, now) =>
            {
                user.ResetTwoFactor(now);
                return true;
            },
            "user.second-factor-reset",
            details: null,
            actor,
            cancellationToken);

    private async Task<Result> ChangeAsync(
        Guid userId,
        Guid? actingUserId,
        bool losesAdministration,
        bool endsSessions,
        Func<User, DateTimeOffset, bool> change,
        string action,
        Dictionary<string, string>? details,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (userId == actingUserId)
        {
            return Result.Failure(IdentityErrors.OwnAccount);
        }

        await store.LockAccessAsync(merchantId: null, cancellationToken);
        User? user = await store.FindUserAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        if (losesAdministration
            && user is { IsActive: true, StaffRole: StaffRole.Administrator }
            && await store.CountActiveAdministratorsAsync(cancellationToken) == 1)
        {
            return Result.Failure(IdentityErrors.LastAdministrator);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (!change(user, now))
        {
            return Result.Success();
        }

        if (endsSessions)
        {
            await store.EndSessionsAsync(userId, null, now, cancellationToken);
        }

        store.Outbox.Record(actor, action, "user", userId, null, now, details);
        return await store.SaveAsync(cancellationToken);
    }
}
