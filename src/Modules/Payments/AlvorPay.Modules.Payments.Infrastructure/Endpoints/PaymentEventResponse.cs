using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>One status change of a payment.</summary>
/// <param name="FromStatus">Null for the first one.</param>
/// <param name="Status">The status from then on.</param>
/// <param name="Source">What caused it, such as <c>STATUS_CHECK</c>.</param>
/// <param name="Reason">Why, when there is a reason.</param>
/// <param name="OccurredAt">When.</param>
public sealed record PaymentEventResponse(
    string? FromStatus,
    string Status,
    string Source,
    string? Reason,
    DateTimeOffset OccurredAt)
{
    internal static PaymentEventResponse From(PaymentTransition change) => new(
        change.FromStatus?.ToText(), change.ToStatus.ToText(), change.Source.ToText(), change.Reason, change.OccurredAt);
}
