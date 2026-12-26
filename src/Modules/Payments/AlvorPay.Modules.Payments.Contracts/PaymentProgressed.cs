using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.Modules.Payments.Contracts;

/// <summary>
/// A payment reached a status that is not final. <see cref="PaymentFinished"/> covers the others. Events can
/// arrive in any order, so this one can arrive after the payment has finished.
/// </summary>
[IntegrationEvent("payments.payment-progressed", 1)]
public sealed record PaymentProgressed : IntegrationEvent
{
    public required Guid PaymentId { get; init; }

    /// <summary><c>CREATED</c>, <c>PENDING</c> or <c>PROCESSING</c>.</summary>
    public required string Status { get; init; }
}
