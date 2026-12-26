using System.ComponentModel.DataAnnotations;

namespace AlvorPay.Modules.Identity.Infrastructure.Email;

/// <summary>The SMTP server that sends invitations and password links.</summary>
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; } = 587;

    /// <summary>Only a local test server may work without TLS. Production refuses to start without it.</summary>
    public bool UseTls { get; set; } = true;

    public string? UserName { get; set; }

    public string? Password { get; set; }

    [Required]
    public string From { get; set; } = string.Empty;
}
