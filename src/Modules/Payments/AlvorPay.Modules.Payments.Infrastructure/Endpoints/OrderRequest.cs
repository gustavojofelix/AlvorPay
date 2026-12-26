using System.Text.Json;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>What payments and checkout sessions have in common.</summary>
public abstract class OrderRequest
{
    /// <summary>A unique value for this request. Reuse it only to repeat the same request.</summary>
    [FromHeader("Idempotency-Key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>Your own reference, such as an order number.</summary>
    public string? MerchantReference { get; set; }

    /// <summary>The amount in minor units: 15000 means 150.00 MZN.</summary>
    public long Amount { get; set; }

    /// <summary>The currency code. Only MZN is supported.</summary>
    public string? Currency { get; set; }

    /// <summary>What the customer pays for.</summary>
    public string? Description { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    /// <summary>Where the customer goes after paying. HTTPS only.</summary>
    public string? ReturnUrl { get; set; }

    /// <summary>Where the customer goes after giving up. HTTPS only.</summary>
    public string? CancelUrl { get; set; }

    /// <summary>Up to 20 keys and values of your own. Never put personal data or secrets here.</summary>
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>From 1 to 1440 minutes.</summary>
    public int? ExpiresInMinutes { get; set; }

    internal PaymentDetails ToDetails() => new(
        Description,
        CustomerName,
        CustomerEmail,
        ReturnUrl,
        CancelUrl,
        Metadata is { Count: > 0 }
            ? JsonSerializer.Serialize(new SortedDictionary<string, string>(Metadata, StringComparer.Ordinal))
            : null);

    internal TimeSpan? GetLifetime() => ExpiresInMinutes is { } minutes ? TimeSpan.FromMinutes(minutes) : null;
}
