using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ListMerchantsRequest : PageRequest
{
    /// <summary>Part of the name.</summary>
    public string? Name { get; set; }

    /// <summary>ACTIVE or SUSPENDED.</summary>
    public string? Status { get; set; }

    /// <summary>NOT_SUBMITTED, SUBMITTED, VERIFIED or REJECTED.</summary>
    public string? Verification { get; set; }
}
