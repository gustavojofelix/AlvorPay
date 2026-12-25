using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>Remembers a request and its answer, so a repeated request gets the same answer (ADR-007).</summary>
public sealed class IdempotencyRecord : IMerchantOwned
{
    public required Guid ApplicationId { get; init; }

    public required string Operation { get; init; }

    public required string Key { get; init; }

    public required Guid MerchantId { get; init; }

    public required byte[] RequestHash { get; init; }

    /// <summary>The original answer as JSON.</summary>
    public required string Response { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }
}
