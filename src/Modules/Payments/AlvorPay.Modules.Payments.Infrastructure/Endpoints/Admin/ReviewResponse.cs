using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

/// <summary>Something about a payment that a person must look at.</summary>
public record ReviewResponse(
    Guid Id,
    string Reason,
    string Details,
    DateTimeOffset OpenedAt,
    DateTimeOffset? ClosedAt,
    string? Resolution)
{
    internal static ReviewResponse From(PaymentReview review) => new(
        review.Id, review.Reason.ToText(), review.Details, review.OpenedAt, review.ClosedAt, review.Resolution);
}
