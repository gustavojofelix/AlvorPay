namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

/// <param name="NextStep"><c>COMPLETE</c>, <c>ENTER_CODE</c> or <c>SET_UP_AUTHENTICATOR</c>.</param>
/// <param name="User">The person who is signing in.</param>
/// <param name="RecoveryCodes">Shown once, after an authenticator app was set up. Empty otherwise.</param>
public sealed record SignInResponse(string NextStep, UserResponse User, IReadOnlyList<string> RecoveryCodes)
{
    internal static SignInResponse From(Application.SignIn.StartedSession started) => new(
        started.NextStep switch
        {
            Application.SignIn.SignInStep.Complete => "COMPLETE",
            Application.SignIn.SignInStep.EnterCode => "ENTER_CODE",
            _ => "SET_UP_AUTHENTICATOR",
        },
        UserResponse.From(started.User),
        started.RecoveryCodes);
}
