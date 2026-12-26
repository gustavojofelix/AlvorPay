using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.SignIn;

/// <summary>The first step of signing in: email address and password.</summary>
public sealed class SignInHandler(
    IIdentityStore store,
    IPasswords passwords,
    IdentityOptions options,
    TimeProvider timeProvider)
{
    public async Task<Result<StartedSession>> HandleAsync(
        string email,
        string password,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        User? user = await store.FindUserByEmailAsync(email, cancellationToken);
        bool isCorrect = await passwords.CheckAsync(user, password);
        DateTimeOffset now = timeProvider.GetUtcNow();
        if (user is null || user.IsLocked(now))
        {
            return Result.Failure<StartedSession>(IdentityErrors.SignInFailed);
        }

        Actor actor = Actor.User(user.Id, ipAddress);
        if (!isCorrect || !user.IsActive)
        {
            user.RecordFailedSignIn(now);
            store.Outbox.Record(actor, "user.sign-in-failed", "user", user.Id, null, now);
            // Counting the failure matters more than a simultaneous attempt that was saved first.
            await store.SaveAsync(cancellationToken);
            return Result.Failure<StartedSession>(IdentityErrors.SignInFailed);
        }

        // With a second factor, only the correct code clears the count. Otherwise someone with the
        // password could try codes for ever.
        if (!user.IsTwoFactorEnabled)
        {
            user.ClearFailedSignIns();
        }

        string token = SecureToken.Generate();
        UserSession session = UserSession.Start(user.Id, SecureToken.Hash(token), now);
        SignInStep next = user.IsTwoFactorEnabled ? SignInStep.EnterCode : SignInStep.SetUpAuthenticator;
        if (!options.RequireSecondFactor && !user.IsTwoFactorEnabled)
        {
            token = SecureToken.Generate();
            session.ConfirmSecondFactor(SecureToken.Hash(token), now);
            next = SignInStep.Complete;
            store.Outbox.Record(actor, "user.signed-in", "user", user.Id, null, now);
        }

        store.Add(session);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess
            ? Result.Success(new StartedSession(user, token, next, []))
            : Result.Failure<StartedSession>(saved.Error);
    }
}
