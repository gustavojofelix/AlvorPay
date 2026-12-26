using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Providers.Contracts;

/// <param name="Reference">AlvorPay's unique reference for this refund. It never changes.</param>
/// <param name="PaymentReference">AlvorPay's reference of the collection to give back.</param>
/// <param name="ProviderPaymentReference">The provider's own reference of that collection, if it gave one.</param>
/// <param name="Amount">How much to give back.</param>
public sealed record RefundSubmission(
    string Reference,
    string PaymentReference,
    string? ProviderPaymentReference,
    Money Amount);
