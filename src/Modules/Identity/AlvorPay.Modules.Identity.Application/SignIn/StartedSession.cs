using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.SignIn;

/// <summary>A new session with the token for its cookie. The text form leaves the token out.</summary>
public sealed record StartedSession(User User, string Token, SignInStep NextStep, IReadOnlyList<string> RecoveryCodes)
{
    public override string ToString() => $"Session of user {User.Id}";
}
