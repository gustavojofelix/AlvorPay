namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class SignInRequest
{
    public string? Email { get; set; }

    public string? Password { get; set; }
}
