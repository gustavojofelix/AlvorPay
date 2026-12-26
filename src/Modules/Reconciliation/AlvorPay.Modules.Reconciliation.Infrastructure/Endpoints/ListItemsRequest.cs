using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ListItemsRequest : PageRequest
{
    public Guid? BatchId { get; set; }

    /// <summary>Such as AMOUNT_MISMATCH.</summary>
    public string? Finding { get; set; }

    /// <summary>Only discrepancies that nobody has explained, in batches that nothing has replaced.</summary>
    public bool OpenOnly { get; set; }
}
