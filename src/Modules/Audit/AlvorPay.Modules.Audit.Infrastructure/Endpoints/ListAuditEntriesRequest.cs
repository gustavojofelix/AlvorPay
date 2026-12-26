using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

public sealed class ListAuditEntriesRequest : PageRequest
{
    /// <summary>For staff, a filter. In the portal, the merchant of the path.</summary>
    public Guid? MerchantId { get; set; }

    /// <summary>Such as webhook.registered.</summary>
    public string? Action { get; set; }

    /// <summary>Such as user:{ID}.</summary>
    public string? Actor { get; set; }

    public string? ResourceType { get; set; }

    public Guid? ResourceId { get; set; }

    public DateTimeOffset? From { get; set; }

    /// <summary>Not included.</summary>
    public DateTimeOffset? To { get; set; }
}
