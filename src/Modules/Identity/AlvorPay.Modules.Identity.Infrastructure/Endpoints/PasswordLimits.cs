namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints;

internal static class PasswordLimits
{
    /// <summary>Hashing takes longer for longer text, so an endless password could keep the API busy.</summary>
    public const int MaxLength = 128;
}
