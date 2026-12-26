using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.Modules.Payments.Contracts;

/// <summary>A refund was created or changed its status. Events can arrive in any order.</summary>
[IntegrationEvent("payments.refund-status-changed", 1)]
public sealed record RefundStatusChanged : IntegrationEvent
{
    public required Guid RefundId { get; init; }

    public required Guid PaymentId { get; init; }

    /// <summary><c>PENDING</c>, <c>PROCESSING</c>, <c>SUCCEEDED</c> or <c>FAILED</c>.</summary>
    public required string Status { get; init; }
}
