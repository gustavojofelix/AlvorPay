using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.SignIn;

public sealed class SessionAuthenticator(IIdentityStore store, TimeProvider timeProvider) : ISessionAuthenticator
{
    public async Task<AuthenticatedUser?> AuthenticateAsync(
        string sessionToken,
        CancellationToken cancellationToken)
    {
        UserSession? session = await store.FindSessionAsync(SecureToken.Hash(sessionToken), cancellationToken);
        DateTimeOffset now = timeProvider.GetUtcNow();
        if (session is null || !session.IsOpen(now))
        {
            return null;
        }

        User? user = await store.FindUserAsync(session.UserId, cancellationToken);
        if (user is not { IsActive: true })
        {
            return null;
        }

        if (session.IsComplete && session.Touch(now))
        {
            // Two requests at the same moment both extend the session, so losing the race does no harm.
            await store.SaveAsync(cancellationToken);
        }

        return new AuthenticatedUser(
            user.Id,
            session.Id,
            session.IsComplete,
            session.IsComplete ? RolePermissions.For(user.StaffRole) : []);
    }
}
