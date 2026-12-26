namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

public sealed record PublicPaymentResponse(
    Guid Id,
    string Method,
    string Status,
    string? FailureReason,
    DateTimeOffset UpdatedAt);
