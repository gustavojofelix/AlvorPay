using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class ListInvoicesRequest : PageRequest
{
    public Guid? MerchantId { get; set; }

    /// <summary>DRAFT, ISSUED, PAID or VOID.</summary>
    public string? Status { get; set; }
}
