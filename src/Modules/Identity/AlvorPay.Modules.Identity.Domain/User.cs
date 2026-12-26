namespace AlvorPay.Modules.Identity.Domain;

/// <summary>
/// A person who can sign in to a portal. ASP.NET Core Identity reads and changes the sign-in fields
/// through its user store (ADR-016).
/// </summary>
public sealed class User
{
    public const int MaxNameLength = 200;
    public const int MaxEmailLength = 254;
    public const int FailuresBeforeLock = 5;

    public static readonly TimeSpan LockTime = TimeSpan.FromMinutes(15);

    private readonly List<RecoveryCode> _recoveryCodes = [];

    private User(
        Guid id,
        string name,
        string email,
        string normalizedEmail,
        string securityStamp,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        Name = name;
        Email = email;
        NormalizedEmail = normalizedEmail;
        SecurityStamp = securityStamp;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public string Email { get; private set; }

    public string NormalizedEmail { get; private set; }

    public DateTimeOffset? EmailConfirmedAt { get; private set; }

    /// <summary>Empty until the person accepts the invitation.</summary>
    public string? PasswordHash { get; private set; }

    public string SecurityStamp { get; private set; }

    public int FailedSignIns { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    /// <summary>The key of the authenticator app, encrypted. A copy of the database does not reveal it.</summary>
    public byte[]? EncryptedAuthenticatorKey { get; private set; }

    public bool IsTwoFactorEnabled { get; private set; }

    /// <summary>The time step of the last accepted code, so that no code works twice.</summary>
    public long? LastAuthenticatorStep { get; private set; }

    /// <summary>Set for Alvor staff only.</summary>
    public StaffRole? StaffRole { get; private set; }

    public DateTimeOffset? DisabledAt { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public bool IsActive => DisabledAt is null;

    public IReadOnlyList<RecoveryCode> RecoveryCodes => _recoveryCodes;

    public static User Invite(string name, string email, StaffRole? staffRole, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        string address = email.Trim();
        return new User(
            Guid.CreateVersion7(now),
            name.Trim(),
            address,
            NormalizeEmail(address),
            Guid.NewGuid().ToString("N"),
            now,
            now)
        {
            StaffRole = staffRole,
        };
    }

    public static string NormalizeEmail(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        return email.Trim().ToUpperInvariant();
    }

    public void Rename(string name, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        UpdatedAt = now;
    }

    public void ConfirmEmail(DateTimeOffset now) => EmailConfirmedAt ??= now;

    public void SetPasswordHash(string? passwordHash, DateTimeOffset now)
    {
        PasswordHash = passwordHash;
        UpdatedAt = now;
    }

    public void SetSecurityStamp(string securityStamp) => SecurityStamp = securityStamp;

    public bool IsLocked(DateTimeOffset now) => LockedUntil > now;

    /// <summary>Counts a wrong password or code. Too many lock the account for a while.</summary>
    public void RecordFailedSignIn(DateTimeOffset now)
    {
        FailedSignIns++;
        if (FailedSignIns >= FailuresBeforeLock)
        {
            FailedSignIns = 0;
            LockedUntil = now + LockTime;
        }
    }

    public void ClearFailedSignIns()
    {
        FailedSignIns = 0;
        LockedUntil = null;
    }

    /// <summary>Prepares a new authenticator app. It counts only after a code from it is confirmed.</summary>
    public void SetAuthenticatorKey(byte[] encryptedKey, DateTimeOffset now)
    {
        EncryptedAuthenticatorKey = encryptedKey;
        IsTwoFactorEnabled = false;
        LastAuthenticatorStep = null;
        UpdatedAt = now;
    }

    /// <returns>False when this code, or a later one, was already accepted.</returns>
    public bool AcceptAuthenticatorStep(long step)
    {
        if (LastAuthenticatorStep >= step)
        {
            return false;
        }

        LastAuthenticatorStep = step;
        return true;
    }

    public void EnableTwoFactor(IEnumerable<byte[]> recoveryCodeHashes, DateTimeOffset now)
    {
        if (EncryptedAuthenticatorKey is null)
        {
            throw new InvalidOperationException("Set up an authenticator app first.");
        }

        IsTwoFactorEnabled = true;
        ReplaceRecoveryCodes(recoveryCodeHashes, now);
    }

    public void ReplaceRecoveryCodes(IEnumerable<byte[]> codeHashes, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(codeHashes);
        foreach (RecoveryCode old in _recoveryCodes)
        {
            old.Retire(now);
        }

        _recoveryCodes.AddRange(codeHashes.Select(hash =>
            new RecoveryCode(Guid.CreateVersion7(now), Id, hash, now)));
        UpdatedAt = now;
    }

    /// <summary>Uses up a recovery code.</summary>
    /// <returns>False when no unused code has this hash.</returns>
    public bool UseRecoveryCode(ReadOnlySpan<byte> codeHash, DateTimeOffset now)
    {
        foreach (RecoveryCode code in _recoveryCodes)
        {
            if (code.RetiredAt is null && codeHash.SequenceEqual(code.CodeHash))
            {
                code.Retire(now);
                return true;
            }
        }

        return false;
    }

    /// <summary>Removes the second factor, so that the next sign-in sets up a new one.</summary>
    public void ResetTwoFactor(DateTimeOffset now)
    {
        EncryptedAuthenticatorKey = null;
        IsTwoFactorEnabled = false;
        LastAuthenticatorStep = null;
        ReplaceRecoveryCodes([], now);
    }

    public void ChangeStaffRole(StaffRole? role, DateTimeOffset now)
    {
        StaffRole = role;
        UpdatedAt = now;
    }

    /// <returns>False when nothing changed.</returns>
    public bool SetActive(bool isActive, DateTimeOffset now)
    {
        if (IsActive == isActive)
        {
            return false;
        }

        DisabledAt = isActive ? null : now;
        UpdatedAt = now;
        return true;
    }
}
