namespace AlvorPay.Modules.Identity.Domain;

/// <summary>What a link sent by email allows.</summary>
public enum LinkPurpose
{
    Invitation,
    PasswordReset,
    EmailVerification,
}
