using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Application.Refunds;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CreateRefundRequest
{
    /// <summary>The payment.</summary>
    public Guid Id { get; set; }

    /// <summary>A unique value for this refund. Reuse it only to repeat the same request.</summary>
    [FromHeader("Idempotency-Key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>How much to give back, in minor units. Everything that is left, if you leave it out.</summary>
    public long? Amount { get; set; }

    /// <summary>Why. Never include personal data.</summary>
    public string? Reason { get; set; }

    internal CreateRefund ToCommand(Guid? applicationId, Actor actor, string? traceId) =>
        new(Id, applicationId, IdempotencyKey!, Amount, Reason!.Trim(), actor, traceId);
}
