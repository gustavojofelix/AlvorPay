namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class InviteOwnerRequest
{
    public Guid MerchantId { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }
}
