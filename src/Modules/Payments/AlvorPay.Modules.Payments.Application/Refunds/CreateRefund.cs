using AlvorPay.Modules.Audit.Contracts;

namespace AlvorPay.Modules.Payments.Application.Refunds;

/// <param name="PaymentId">The payment to give back.</param>
/// <param name="ApplicationId">The application that asks, or null for a member of the merchant.</param>
/// <param name="IdempotencyKey">Repeats of the same request share it.</param>
/// <param name="Amount">In minor units. Null gives back everything that is left.</param>
/// <param name="Reason">Why. Never include personal data.</param>
/// <param name="Actor">Who asks, for the audit log.</param>
/// <param name="TraceId">The trace of the request.</param>
public sealed record CreateRefund(
    Guid PaymentId,
    Guid? ApplicationId,
    string IdempotencyKey,
    long? Amount,
    string Reason,
    Actor Actor,
    string? TraceId);
