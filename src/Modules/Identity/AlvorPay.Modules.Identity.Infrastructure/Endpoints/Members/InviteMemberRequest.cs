namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class InviteMemberRequest
{
    public Guid MerchantId { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    /// <summary>OWNER, ADMINISTRATOR, DEVELOPER, FINANCE or VIEWER.</summary>
    public string? Role { get; set; }
}
