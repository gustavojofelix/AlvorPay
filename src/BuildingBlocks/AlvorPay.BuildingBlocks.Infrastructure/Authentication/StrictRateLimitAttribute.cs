namespace AlvorPay.BuildingBlocks.Infrastructure.Authentication;

/// <summary>Marks endpoints that someone could abuse to guess secrets or annoy people.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class StrictRateLimitAttribute : Attribute;
