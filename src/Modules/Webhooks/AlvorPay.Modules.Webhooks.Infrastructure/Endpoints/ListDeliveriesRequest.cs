using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

public sealed class ListDeliveriesRequest : PageRequest
{
    /// <summary>Only for staff. Members see one merchant anyway.</summary>
    public Guid? MerchantId { get; set; }

    /// <summary>Also finds what was sent to addresses that the application has removed since.</summary>
    public Guid? ApplicationId { get; set; }

    public Guid? WebhookId { get; set; }

    public Guid? PaymentId { get; set; }

    /// <summary>PENDING, DELIVERED, DEAD or CANCELLED.</summary>
    public string? Status { get; set; }

    public string? EventType { get; set; }
}
