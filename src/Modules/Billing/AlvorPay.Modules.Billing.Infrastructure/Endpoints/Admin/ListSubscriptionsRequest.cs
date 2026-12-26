using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListSubscriptionsRequest : PageRequest
{
    public Guid? MerchantId { get; set; }

    /// <summary>Leaves out cancelled ones.</summary>
    public bool ActiveOnly { get; set; }
}
