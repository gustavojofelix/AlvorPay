namespace AlvorPay.Modules.Identity.Application;

public sealed class IdentityOptions
{
    public const string SectionName = "Identity";

    /// <summary>Where the links in emails lead, such as <c>https://portal.example.com</c>.</summary>
    public string PortalUrl { get; set; } = string.Empty;

    /// <summary>
    /// The portal of Alvor staff, such as <c>https://admin.example.com</c>. Links for staff lead there.
    /// Without it, they lead to <see cref="PortalUrl"/>, which accepts them too.
    /// </summary>
    public string AdminPortalUrl { get; set; } = string.Empty;

    /// <summary>256-bit Base64 keys by ID. They encrypt authenticator keys.</summary>
    public Dictionary<string, string> EncryptionKeys { get; } = [];

    public string ActiveEncryptionKey { get; set; } = string.Empty;

    /// <summary>
    /// Off only for local work and automated tests. Production refuses to start without it.
    /// </summary>
    public bool RequireSecondFactor { get; set; } = true;

    public TimeSpan InvitationLifetime { get; set; } = TimeSpan.FromDays(3);

    public TimeSpan PasswordResetLifetime { get; set; } = TimeSpan.FromMinutes(30);

    public TimeSpan EmailVerificationLifetime { get; set; } = TimeSpan.FromDays(1);
}
