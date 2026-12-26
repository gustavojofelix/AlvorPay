using System.Security.Cryptography;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.SignIn;

/// <summary>The second step of signing in: a code from an authenticator app, or a recovery code.</summary>
public sealed class SecondFactorHandler(
    IIdentityStore store,
    IAuthenticatorCodes codes,
    TimeProvider timeProvider)
{
    private const int RecoveryCodeCount = 10;
    private const int RecoveryCodeBytes = 10;

    /// <summary>Creates a key for the app. Possible only while no app is set up.</summary>
    public async Task<Result<string>> PrepareAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        (UserSession? session, User? user) = await FindAsync(sessionId, cancellationToken);
        if (session is null || user is null)
        {
            return Result.Failure<string>(IdentityErrors.SignInFailed);
        }

        if (user.IsTwoFactorEnabled)
        {
            return Result.Failure<string>(IdentityErrors.SecondFactorAlreadySet);
        }

        string key = codes.Prepare(user, timeProvider.GetUtcNow());
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? Result.Success(key) : Result.Failure<string>(saved.Error);
    }

    public async Task<Result<StartedSession>> ConfirmAsync(
        Guid sessionId,
        string code,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        (UserSession? session, User? user) = await FindAsync(sessionId, cancellationToken);
        DateTimeOffset now = timeProvider.GetUtcNow();
        if (session is null || user is null || session.IsComplete || !session.IsOpen(now) || user.IsLocked(now))
        {
            return Result.Failure<StartedSession>(IdentityErrors.SignInFailed);
        }

        if (user.EncryptedAuthenticatorKey is null)
        {
            return Result.Failure<StartedSession>(IdentityErrors.SecondFactorNotSet);
        }

        Actor actor = Actor.User(user.Id, ipAddress);
        bool isRecovery = user.IsTwoFactorEnabled
            && user.UseRecoveryCode(SecureToken.Hash(NormalizeRecoveryCode(code)), now);
        if (!isRecovery && !codes.Accept(user, code.Trim(), now))
        {
            user.RecordFailedSignIn(now);
            store.Outbox.Record(actor, "user.second-factor-failed", "user", user.Id, null, now);
            await store.SaveAsync(cancellationToken);
            return Result.Failure<StartedSession>(IdentityErrors.CodeInvalid);
        }

        List<string> recoveryCodes = [];
        if (!user.IsTwoFactorEnabled)
        {
            recoveryCodes = [.. Enumerable.Range(0, RecoveryCodeCount).Select(_ => GenerateRecoveryCode())];
            user.EnableTwoFactor(
                recoveryCodes.Select(value => SecureToken.Hash(NormalizeRecoveryCode(value))), now);
            store.Outbox.Record(actor, "user.second-factor-enabled", "user", user.Id, null, now);
        }

        user.ClearFailedSignIns();
        string token = SecureToken.Generate();
        session.ConfirmSecondFactor(SecureToken.Hash(token), now);
        store.Outbox.Record(
            actor,
            "user.signed-in",
            "user",
            user.Id,
            null,
            now,
            new Dictionary<string, string> { ["secondFactor"] = isRecovery ? "recovery-code" : "authenticator" });

        // The version check on the user makes sure that two requests cannot both use one code.
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess
            ? Result.Success(new StartedSession(user, token, SignInStep.Complete, recoveryCodes))
            : Result.Failure<StartedSession>(saved.Error);
    }

    private static string GenerateRecoveryCode()
    {
        string text = RandomNumberGenerator.GetHexString(RecoveryCodeBytes * 2, lowercase: true);
        return string.Join('-', text.Chunk(5).Select(part => new string(part)));
    }

    private static string NormalizeRecoveryCode(string code) =>
        code.Replace("-", string.Empty, StringComparison.Ordinal).Trim().ToLowerInvariant();

    private async Task<(UserSession? Session, User? User)> FindAsync(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        UserSession? session = await store.FindSessionAsync(sessionId, cancellationToken);
        return session is null
            ? (null, null)
            : (session, await store.FindUserAsync(session.UserId, cancellationToken));
    }
}
