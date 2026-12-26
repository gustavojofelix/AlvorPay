using System.Text.Json;

namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

/// <param name="Merchant">Null for actions that concern no merchant.</param>
/// <param name="Actor">Such as <c>user:{ID}</c>.</param>
/// <param name="Origin">The program that the action came from.</param>
/// <param name="IpAddress">Shown to Alvor staff only.</param>
/// <param name="CorrelationId">The trace ID of the request.</param>
/// <param name="Details">What changed, as short texts.</param>
public sealed record AuditEntryResponse(
    Guid Id,
    DateTimeOffset OccurredAt,
    AuditedMerchant? Merchant,
    string Actor,
    string Origin,
    string Action,
    string ResourceType,
    Guid ResourceId,
    string? IpAddress,
    string? CorrelationId,
    IReadOnlyDictionary<string, string>? Details)
{
    internal static AuditEntryResponse From(AuditEntry entry, string? merchantName, bool showsAddress) => new(
        entry.Id,
        entry.OccurredAt,
        entry.MerchantId is { } merchantId ? new AuditedMerchant(merchantId, merchantName) : null,
        entry.Actor,
        entry.Origin,
        entry.Action,
        entry.ResourceType,
        entry.ResourceId,
        showsAddress ? entry.IpAddress : null,
        entry.CorrelationId,
        entry.Details is null ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(entry.Details));
}
