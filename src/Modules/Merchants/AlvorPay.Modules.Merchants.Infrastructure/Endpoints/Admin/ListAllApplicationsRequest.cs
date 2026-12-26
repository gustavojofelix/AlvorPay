using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ListAllApplicationsRequest : PageRequest
{
    public Guid? MerchantId { get; set; }
}
