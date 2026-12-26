namespace AlvorPay.BuildingBlocks.Infrastructure.Authentication;

/// <summary>
/// Marks endpoints that many people behind one address, or a provider, call without a key. They need more
/// room than other anonymous requests.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class PublicRateLimitAttribute : Attribute;
