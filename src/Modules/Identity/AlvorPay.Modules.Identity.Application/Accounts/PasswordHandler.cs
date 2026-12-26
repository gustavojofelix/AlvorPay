using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.Accounts;

/// <summary>Replaces forgotten and known passwords, and accepts invitations.</summary>
public sealed class PasswordHandler(
    IIdentityStore store,
    IPasswords passwords,
    IdentityOptions options,
    TimeProvider timeProvider)
{
    /// <summary>Sends a link if the address has an account. The answer is the same either way.</summary>
    public async Task RequestResetAsync(string email, CancellationToken cancellationToken)
    {
        User? user = await store.FindUserByEmailAsync(email, cancellationToken);
        // Someone who never accepted an invitation needs a new invitation, not a reset.
        if (user is not { IsActive: true, PasswordHash: not null })
        {
            return;
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        await store.RetireLinksAsync(user.Id, LinkPurpose.PasswordReset, now, cancellationToken);
        store.Add(EmailLink.Create(user.Id, LinkPurpose.PasswordReset, options.PasswordResetLifetime, now));
        await store.SaveAsync(cancellationToken);
    }

    /// <summary>Sets a password with the link of a reset or an invitation, and ends every session.</summary>
    public async Task<Result> UseLinkAsync(
        LinkPurpose purpose,
        string token,
        string password,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        EmailLink? link = await store.FindLinkAsync(SecureToken.Hash(token), cancellationToken);
        if (link is null || !link.IsUsable(purpose, now))
        {
            return Result.Failure(IdentityErrors.LinkInvalid);
        }

        User? user = await store.FindUserAsync(link.UserId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return Result.Failure(IdentityErrors.LinkInvalid);
        }

        Result set = await passwords.SetAsync(user, password);
        if (!set.IsSuccess)
        {
            return set;
        }

        link.Retire(now);
        user.ClearFailedSignIns();
        // Only the owner of the address can have received the link.
        user.ConfirmEmail(now);
        await store.EndSessionsAsync(user.Id, null, now, cancellationToken);
        string action = purpose == LinkPurpose.Invitation ? "user.invitation-accepted" : "user.password-reset";
        store.Outbox.Record(Actor.User(user.Id, ipAddress), action, "user", user.Id, null, now);
        return await store.SaveAsync(cancellationToken);
    }

    public async Task<Result> ChangeAsync(
        Guid userId,
        Guid sessionId,
        string currentPassword,
        string newPassword,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        User? user = await store.FindUserAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (user.IsLocked(now) || !await passwords.CheckAsync(user, currentPassword))
        {
            user.RecordFailedSignIn(now);
            await store.SaveAsync(cancellationToken);
            return Result.Failure(IdentityErrors.WeakPassword("The current password is wrong."));
        }

        Result set = await passwords.SetAsync(user, newPassword);
        if (!set.IsSuccess)
        {
            return set;
        }

        user.ClearFailedSignIns();
        await store.EndSessionsAsync(userId, sessionId, now, cancellationToken);
        store.Outbox.Record(Actor.User(userId, ipAddress), "user.password-changed", "user", userId, null, now);
        return await store.SaveAsync(cancellationToken);
    }
}
