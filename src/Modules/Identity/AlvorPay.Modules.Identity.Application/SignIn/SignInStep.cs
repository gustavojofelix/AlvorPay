namespace AlvorPay.Modules.Identity.Application.SignIn;

/// <summary>What the person must do next.</summary>
public enum SignInStep
{
    Complete,
    EnterCode,
    SetUpAuthenticator,
}
