namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

/// <param name="Method">Such as <c>MPESA</c>.</param>
/// <param name="Provider">Null when no provider handles it, so payments with it are refused.</param>
/// <param name="StatusQuery">Whether the provider can be asked for the result of a payment.</param>
/// <param name="Succeeded">Recent payments that succeeded.</param>
/// <param name="Failed">Recent payments that failed.</param>
/// <param name="Open">Recent payments without a final result.</param>
public sealed record MethodRouteResponse(
    string Method,
    string? Provider,
    bool StatusQuery,
    long Succeeded,
    long Failed,
    long Open);
