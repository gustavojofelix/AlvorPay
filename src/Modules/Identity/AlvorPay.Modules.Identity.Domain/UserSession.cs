namespace AlvorPay.Modules.Identity.Domain;

/// <summary>
/// A signed-in browser. It is checked on every request, so ending it takes effect at once. Until the
/// second factor is confirmed, it only allows that step.
/// </summary>
public sealed class UserSession
{
    public static readonly TimeSpan IdleLimit = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan TotalLimit = TimeSpan.FromHours(12);
    public static readonly TimeSpan SecondFactorLimit = TimeSpan.FromMinutes(10);

    // Saving every request would write to the database for each read.
    private static readonly TimeSpan ActivityPrecision = TimeSpan.FromMinutes(1);

    private UserSession(
        Guid id,
        Guid userId,
        byte[] tokenHash,
        DateTimeOffset createdAt,
        DateTimeOffset lastSeenAt)
    {
        Id = id;
        UserId = userId;
        TokenHash = tokenHash;
        CreatedAt = createdAt;
        LastSeenAt = lastSeenAt;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public byte[] TokenHash { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset LastSeenAt { get; private set; }

    public DateTimeOffset? SecondFactorAt { get; private set; }

    public DateTimeOffset? EndedAt { get; private set; }

    public bool IsComplete => SecondFactorAt is not null;

    public static UserSession Start(Guid userId, byte[] tokenHash, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), userId, tokenHash, now, now);

    public bool IsOpen(DateTimeOffset now) =>
        EndedAt is null
        && now < CreatedAt + (IsComplete ? TotalLimit : SecondFactorLimit)
        && now < LastSeenAt + IdleLimit;

    /// <summary>Completes the sign-in. The new token makes one captured before this step useless.</summary>
    public void ConfirmSecondFactor(byte[] newTokenHash, DateTimeOffset now)
    {
        if (!IsOpen(now) || IsComplete)
        {
            throw new InvalidOperationException("Only an open, incomplete session can be confirmed.");
        }

        TokenHash = newTokenHash;
        SecondFactorAt = now;
        LastSeenAt = now;
    }

    /// <returns>True when the change is worth saving.</returns>
    public bool Touch(DateTimeOffset now)
    {
        if (now - LastSeenAt < ActivityPrecision)
        {
            return false;
        }

        LastSeenAt = now;
        return true;
    }

    public void End(DateTimeOffset now) => EndedAt ??= now;
}
