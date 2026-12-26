using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What a provider said about a refund.</summary>
public sealed record RefundEvidence(
    PaymentOutcome Outcome,
    string? ProviderReference = null,
    Money? RefundedAmount = null,
    string? FailureReason = null);
