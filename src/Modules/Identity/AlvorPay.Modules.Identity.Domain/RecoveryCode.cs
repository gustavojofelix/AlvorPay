namespace AlvorPay.Modules.Identity.Domain;

/// <summary>Replaces the authenticator app once. Only the hash of the code is stored.</summary>
public sealed class RecoveryCode
{
    internal RecoveryCode(Guid id, Guid userId, byte[] codeHash, DateTimeOffset createdAt)
    {
        Id = id;
        UserId = userId;
        CodeHash = codeHash;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public byte[] CodeHash { get; }

    public DateTimeOffset CreatedAt { get; }

    /// <summary>When it was used, or replaced by a new set.</summary>
    public DateTimeOffset? RetiredAt { get; private set; }

    internal void Retire(DateTimeOffset now) => RetiredAt ??= now;
}
