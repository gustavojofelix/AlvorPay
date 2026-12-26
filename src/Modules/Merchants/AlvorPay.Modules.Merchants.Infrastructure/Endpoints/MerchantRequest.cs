namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <summary>A request that is only about the merchant in the path.</summary>
public sealed class MerchantRequest
{
    public Guid MerchantId { get; set; }
}
