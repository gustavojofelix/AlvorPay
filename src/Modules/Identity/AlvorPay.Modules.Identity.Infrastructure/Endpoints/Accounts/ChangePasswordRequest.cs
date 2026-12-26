namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class ChangePasswordRequest
{
    public string? CurrentPassword { get; set; }

    public string? NewPassword { get; set; }
}
