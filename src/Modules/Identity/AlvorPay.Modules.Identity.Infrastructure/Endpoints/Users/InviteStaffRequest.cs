namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class InviteStaffRequest
{
    public string? Name { get; set; }

    public string? Email { get; set; }

    /// <summary>ADMINISTRATOR, OPERATIONS, FINANCE or SUPPORT.</summary>
    public string? Role { get; set; }
}
