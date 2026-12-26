namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

/// <summary>Amounts in minor units. Leave one out to remove that limit.</summary>
public sealed class ChangeLimitsRequest
{
    public Guid MerchantId { get; set; }

    public long? MinAmount { get; set; }

    public long? MaxAmount { get; set; }

    public long? DailyAmount { get; set; }
}
