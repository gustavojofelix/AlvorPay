namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

/// <param name="Days">How many days the figures cover, today included.</param>
/// <param name="Counts">Payments by status, including zeros.</param>
/// <param name="OpenReviews">All of them, whatever their age.</param>
/// <param name="OpenRefunds">Refunds without a final result.</param>
/// <param name="Methods">Every payment method.</param>
public sealed record PaymentOverviewResponse(
    int Days,
    IReadOnlyDictionary<string, long> Counts,
    long OpenReviews,
    long OpenRefunds,
    IReadOnlyList<MethodRouteResponse> Methods);
