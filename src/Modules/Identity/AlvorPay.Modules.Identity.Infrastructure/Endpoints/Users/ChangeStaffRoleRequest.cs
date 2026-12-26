namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ChangeStaffRoleRequest
{
    public Guid UserId { get; set; }

    /// <summary>ADMINISTRATOR, OPERATIONS, FINANCE or SUPPORT. Null removes staff access.</summary>
    public string? Role { get; set; }
}
