namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class LinkPasswordRequest
{
    /// <summary>The token from the link in the email.</summary>
    public string? Token { get; set; }

    public string? Password { get; set; }
}
