namespace AlvorPay.Modules.Identity.Domain;

/// <summary>
/// A link that is sent by email, works once and expires. Its token is created when the email is sent and
/// only the hash is stored, so neither the database nor a queue ever holds a usable link.
/// </summary>
public sealed class EmailLink
{
    public const int MaxSendAttempts = 8;

    private EmailLink(
        Guid id,
        Guid userId,
        LinkPurpose purpose,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt)
    {
        Id = id;
        UserId = userId;
        Purpose = purpose;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; }

    public Guid UserId { get; }

    public LinkPurpose Purpose { get; }

    /// <summary>Empty until the email is sent. Sending again replaces it.</summary>
    public byte[]? TokenHash { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset ExpiresAt { get; }

    public int SendAttempts { get; private set; }

    /// <summary>When the email needs attention next. Empty once it was sent or given up.</summary>
    public DateTimeOffset? NextSendAt { get; private set; }

    public DateTimeOffset? SentAt { get; private set; }

    /// <summary>When it was used, or replaced by a newer link.</summary>
    public DateTimeOffset? RetiredAt { get; private set; }

    public static EmailLink Create(Guid userId, LinkPurpose purpose, TimeSpan lifetime, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), userId, purpose, now, now + lifetime) { NextSendAt = now };

    /// <summary>Reserves the link for one attempt to send it.</summary>
    /// <returns>False when there is nothing left to send.</returns>
    public bool BeginSending(byte[] tokenHash, DateTimeOffset now)
    {
        if (RetiredAt is not null || now >= ExpiresAt || SendAttempts >= MaxSendAttempts)
        {
            NextSendAt = null;
            return false;
        }

        TokenHash = tokenHash;
        SendAttempts++;
        // If this attempt fails or the worker stops, the next one starts after this delay.
        NextSendAt = now + TimeSpan.FromMinutes(1 << (SendAttempts - 1));
        return true;
    }

    public void MarkSent(DateTimeOffset now)
    {
        SentAt = now;
        NextSendAt = null;
    }

    public bool IsUsable(LinkPurpose purpose, DateTimeOffset now) =>
        Purpose == purpose && RetiredAt is null && now < ExpiresAt;

    public void Retire(DateTimeOffset now)
    {
        RetiredAt ??= now;
        NextSendAt = null;
    }
}
