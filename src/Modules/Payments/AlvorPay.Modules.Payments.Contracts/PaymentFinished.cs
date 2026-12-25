using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.Modules.Payments.Contracts;

/// <summary>A payment reached its final status. Published once for each payment.</summary>
[IntegrationEvent("payments.payment-finished", 1)]
public sealed record PaymentFinished : IntegrationEvent
{
    public required Guid PaymentId { get; init; }

    /// <summary><c>SUCCEEDED</c>, <c>FAILED</c>, <c>EXPIRED</c> or <c>CANCELLED</c>.</summary>
    public required string Status { get; init; }
}
