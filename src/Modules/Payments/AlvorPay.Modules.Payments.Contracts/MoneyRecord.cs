using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Payments.Contracts;

/// <summary>What AlvorPay knows about one submission to a provider.</summary>
/// <param name="Reference">The reference that was sent to the provider.</param>
/// <param name="PaymentId">The payment, or the one that is refunded.</param>
/// <param name="RefundId">The refund, or null for a payment.</param>
/// <param name="MerchantId">The merchant that owns it.</param>
/// <param name="ProviderReference">The provider's own reference, if it gave one.</param>
/// <param name="Amount">How much was asked for.</param>
/// <param name="Status">The status now, such as <c>SUCCEEDED</c>.</param>
/// <param name="HasMoved">Whether AlvorPay believes that the money moved.</param>
public sealed record MoneyRecord(
    string Reference,
    Guid PaymentId,
    Guid? RefundId,
    Guid MerchantId,
    string? ProviderReference,
    Money Amount,
    string Status,
    bool HasMoved);
