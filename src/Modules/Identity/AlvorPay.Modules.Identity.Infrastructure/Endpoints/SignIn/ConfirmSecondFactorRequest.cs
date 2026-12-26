namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class ConfirmSecondFactorRequest
{
    /// <summary>Six digits from the app, or a recovery code.</summary>
    public string? Code { get; set; }
}
