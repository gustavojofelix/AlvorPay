namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class ChangeMemberRequest
{
    public Guid MerchantId { get; set; }

    public Guid UserId { get; set; }

    /// <summary>OWNER, ADMINISTRATOR, DEVELOPER, FINANCE or VIEWER.</summary>
    public string? Role { get; set; }
}
