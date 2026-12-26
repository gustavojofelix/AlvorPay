namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class RemoveMemberRequest
{
    public Guid MerchantId { get; set; }

    public Guid UserId { get; set; }
}
