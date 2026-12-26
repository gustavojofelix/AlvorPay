namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ChangeUserStatusRequest
{
    public Guid UserId { get; set; }

    /// <summary>ACTIVE or DISABLED.</summary>
    public string? Status { get; set; }
}
