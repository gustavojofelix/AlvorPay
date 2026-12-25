using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What a provider said about a payment, and how we learned it.</summary>
public sealed record PaymentEvidence(
    PaymentOutcome Outcome,
    TransitionSource Source,
    string? ProviderReference = null,
    Money? CollectedAmount = null,
    string? FailureReason = null);
