using AlvorPay.Modules.Payments.Application.Refunds;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed record MonitoredPaymentDetails : MonitoredPayment
{
    public MonitoredPaymentDetails(MonitoredPayment payment)
        : base(payment)
    {
    }

    public required string Provider { get; init; }

    /// <summary>Oldest first. Usually none.</summary>
    public required IReadOnlyList<ReviewResponse> Reviews { get; init; }

    public required IReadOnlyList<PaymentEventResponse> Events { get; init; }

    public required IReadOnlyList<RefundView> Refunds { get; init; }
}
