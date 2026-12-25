using System.ComponentModel.DataAnnotations;

namespace AlvorPay.Api.RateLimiting;

/// <summary>Requests allowed in each minute, counted separately by every API instance.</summary>
internal sealed class RateLimitOptions
{
    public const string SectionName = "RateLimits";

    [Range(1, int.MaxValue)]
    public int RequestsPerApplication { get; set; } = 600;

    /// <summary>For requests without a valid key, counted by network address.</summary>
    [Range(1, int.MaxValue)]
    public int AnonymousRequestsPerAddress { get; set; } = 60;
}
