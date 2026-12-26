using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ListBatchesRequest : PageRequest
{
    public string? Provider { get; set; }

    /// <summary>PENDING, COMPLETED, FAILED or SUPERSEDED.</summary>
    public string? Status { get; set; }
}
