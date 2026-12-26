using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.Accounts;

public sealed class ProfileHandler(IIdentityStore store, IdentityOptions options, TimeProvider timeProvider)
{
    public async Task<Result> RenameAsync(Guid userId, string name, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > User.MaxNameLength)
        {
            return Result.Failure(IdentityErrors.Invalid($"The name needs 1 to {User.MaxNameLength} characters."));
        }

        User? user = await store.FindUserAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        user.Rename(name, timeProvider.GetUtcNow());
        return await store.SaveAsync(cancellationToken);
    }

    /// <summary>Sends a verification link, unless the address is already verified.</summary>
    public async Task<Result> RequestVerificationAsync(Guid userId, CancellationToken cancellationToken)
    {
        User? user = await store.FindUserAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(IdentityErrors.UserNotFound);
        }

        if (user.EmailConfirmedAt is not null)
        {
            return Result.Success();
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        await store.RetireLinksAsync(userId, LinkPurpose.EmailVerification, now, cancellationToken);
        store.Add(EmailLink.Create(userId, LinkPurpose.EmailVerification, options.EmailVerificationLifetime, now));
        return await store.SaveAsync(cancellationToken);
    }

    public async Task<Result> VerifyAsync(string token, CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        EmailLink? link = await store.FindLinkAsync(SecureToken.Hash(token), cancellationToken);
        if (link is null || !link.IsUsable(LinkPurpose.EmailVerification, now)
            || await store.FindUserAsync(link.UserId, cancellationToken) is not { IsActive: true } user)
        {
            return Result.Failure(IdentityErrors.LinkInvalid);
        }

        link.Retire(now);
        user.ConfirmEmail(now);
        return await store.SaveAsync(cancellationToken);
    }
}
