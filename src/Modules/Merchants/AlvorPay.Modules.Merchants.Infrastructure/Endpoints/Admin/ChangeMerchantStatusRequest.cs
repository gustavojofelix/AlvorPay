namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangeMerchantStatusRequest
{
    public Guid MerchantId { get; set; }

    /// <summary>ACTIVE or SUSPENDED.</summary>
    public string? Status { get; set; }
}
