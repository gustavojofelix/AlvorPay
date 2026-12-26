using System.Net.Mail;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.Access;

/// <summary>Gives people access. Nobody can register alone (ADR-016).</summary>
public sealed class InvitationHandler(IIdentityStore store, IdentityOptions options, TimeProvider timeProvider)
{
    /// <summary>Adds a person to a merchant and invites them if they have no account.</summary>
    /// <param name="inviterRole">The role of the member who invites, or null when Alvor staff do.</param>
    public async Task<Result<Guid>> InviteMemberAsync(
        Guid merchantId,
        string name,
        string email,
        MerchantRole role,
        MerchantRole? inviterRole,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (Check(name, email) is { } invalid)
        {
            return Result.Failure<Guid>(invalid);
        }

        if (role == MerchantRole.Owner && inviterRole is not null and not MerchantRole.Owner)
        {
            return Result.Failure<Guid>(IdentityErrors.OwnerRequired);
        }

        await store.LockAccessAsync(merchantId, cancellationToken);
        DateTimeOffset now = timeProvider.GetUtcNow();
        User user = await FindOrInviteAsync(name, email, staffRole: null, now, cancellationToken);
        if (await store.FindMembershipAsync(user.Id, merchantId, cancellationToken) is not null)
        {
            return Result.Failure<Guid>(IdentityErrors.AlreadyMember);
        }

        store.Add(Membership.Create(user.Id, merchantId, role, now));
        store.Outbox.Record(
            actor, "member.added", "user", user.Id, merchantId, now, Details("role", role.ToString()));
        return await SaveAsync(user.Id, cancellationToken);
    }

    public async Task<Result<Guid>> InviteStaffAsync(
        string name,
        string email,
        StaffRole role,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (Check(name, email) is { } invalid)
        {
            return Result.Failure<Guid>(invalid);
        }

        await store.LockAccessAsync(merchantId: null, cancellationToken);
        DateTimeOffset now = timeProvider.GetUtcNow();
        User user = await FindOrInviteAsync(name, email, role, now, cancellationToken);
        if (user.StaffRole is not null && user.CreatedAt != now)
        {
            return Result.Failure<Guid>(IdentityErrors.AlreadyStaff);
        }

        user.ChangeStaffRole(role, now);
        store.Outbox.Record(
            actor, "staff.added", "user", user.Id, null, now, Details("role", role.ToString()));
        return await SaveAsync(user.Id, cancellationToken);
    }

    internal static Dictionary<string, string> Details(string key, string value) =>
        new() { [key] = value.ToUpperInvariant() };

    private static Error? Check(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > User.MaxNameLength)
        {
            return IdentityErrors.Invalid($"The name needs 1 to {User.MaxNameLength} characters.");
        }

        return email is { Length: > 0 and <= User.MaxEmailLength }
            && MailAddress.TryCreate(email.Trim(), out MailAddress? address)
            && address.Address == email.Trim()
            && address.Host.Contains('.', StringComparison.Ordinal)
                ? null
                : IdentityErrors.Invalid("The email address is not valid.");
    }

    private async Task<User> FindOrInviteAsync(
        string name,
        string email,
        StaffRole? staffRole,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        User? user = await store.FindUserByEmailAsync(email, cancellationToken);
        if (user is null)
        {
            user = User.Invite(name, email, staffRole, now);
            store.Add(user);
        }

        // Also repeats an invitation that was never accepted.
        if (user.PasswordHash is null)
        {
            await store.RetireLinksAsync(user.Id, LinkPurpose.Invitation, now, cancellationToken);
            store.Add(EmailLink.Create(user.Id, LinkPurpose.Invitation, options.InvitationLifetime, now));
        }

        return user;
    }

    private async Task<Result<Guid>> SaveAsync(Guid userId, CancellationToken cancellationToken)
    {
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? Result.Success(userId) : Result.Failure<Guid>(saved.Error);
    }
}
