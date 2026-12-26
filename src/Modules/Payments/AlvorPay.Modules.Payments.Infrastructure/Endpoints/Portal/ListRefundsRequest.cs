using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListRefundsRequest : PageRequest
{
    /// <summary>PENDING, PROCESSING, SUCCEEDED or FAILED.</summary>
    public string? Status { get; set; }
}
