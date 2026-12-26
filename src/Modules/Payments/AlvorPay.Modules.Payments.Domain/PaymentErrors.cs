using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Payments.Domain;

public static class PaymentErrors
{
    public static readonly Error NotFound =
        new("PAYMENT_NOT_FOUND", "The payment does not exist.", ErrorType.NotFound);

    public static readonly Error MerchantSuspended =
        new("MERCHANT_SUSPENDED", "The merchant is suspended and cannot start payments.", ErrorType.Forbidden);

    public static readonly Error MethodNotAvailable = new(
        "PAYMENT_METHOD_NOT_AVAILABLE", "This payment method is not available.", ErrorType.BusinessRule);

    public static readonly Error MethodNotEnabled = new(
        "PAYMENT_METHOD_NOT_ENABLED",
        "This payment method is not enabled for the merchant. Ask Alvor to enable it.",
        ErrorType.BusinessRule);

    public static readonly Error MerchantNotVerified = new(
        "MERCHANT_NOT_VERIFIED",
        "Alvor must verify the merchant before it can collect real payments.",
        ErrorType.Forbidden);

    public static readonly Error AmountOutsideLimits = new(
        "AMOUNT_OUTSIDE_LIMITS",
        "The amount is smaller or larger than the merchant may collect in one payment.",
        ErrorType.BusinessRule);

    public static readonly Error DailyLimitReached = new(
        "DAILY_LIMIT_REACHED",
        "This payment would exceed what the merchant may collect today.",
        ErrorType.BusinessRule);

    public static readonly Error NotCancellable = new(
        "PAYMENT_NOT_CANCELLABLE", "The payment has already finished.", ErrorType.BusinessRule);

    public static readonly Error CancellationNotSupported = new(
        "CANCELLATION_NOT_SUPPORTED",
        "The payment was already sent, and its provider cannot stop it.",
        ErrorType.BusinessRule);

    public static readonly Error PaymentNotRefundable = new(
        "PAYMENT_NOT_REFUNDABLE", "Only a succeeded payment can be refunded.", ErrorType.BusinessRule);

    public static readonly Error RefundTooLarge = new(
        "REFUND_TOO_LARGE",
        "The refund is larger than what is left of the payment.",
        ErrorType.BusinessRule);

    public static readonly Error RefundNotSupported = new(
        "REFUND_NOT_SUPPORTED", "The provider of this payment cannot give money back.", ErrorType.BusinessRule);

    public static readonly Error PartialRefundNotSupported = new(
        "PARTIAL_REFUND_NOT_SUPPORTED",
        "The provider of this payment can only give back the whole amount.",
        ErrorType.BusinessRule);

    public static readonly Error RefundNotFound =
        new("REFUND_NOT_FOUND", "The refund does not exist.", ErrorType.NotFound);

    public static readonly Error SessionNotFound =
        new("CHECKOUT_SESSION_NOT_FOUND", "The checkout session does not exist.", ErrorType.NotFound);

    public static readonly Error SessionPaid =
        new("CHECKOUT_SESSION_PAID", "This was already paid.", ErrorType.Conflict);

    public static readonly Error SessionBusy = new(
        "CHECKOUT_PAYMENT_IN_PROGRESS",
        "A payment is already under way. Wait for its result.",
        ErrorType.Conflict);

    public static readonly Error SessionExpired =
        new("CHECKOUT_SESSION_EXPIRED", "The checkout session has expired.", ErrorType.BusinessRule);

    public static readonly Error KeyInProgress = new(
        "IDEMPOTENCY_KEY_IN_PROGRESS",
        "A request with this idempotency key is still running. Try again shortly.",
        ErrorType.Conflict);

    public static readonly Error KeyReused = new(
        "IDEMPOTENCY_KEY_REUSED",
        "This idempotency key was already used with a different request.",
        ErrorType.BusinessRule);

    public static readonly Error ReviewNotFound =
        new("REVIEW_NOT_FOUND", "There is no open review with this ID.", ErrorType.NotFound);

    public static readonly Error InvalidResolution =
        new("INVALID_RESOLUTION", "Explain the resolution in 1 to 1000 characters.", ErrorType.Validation);

    public static readonly Error PaymentNotFinished = new(
        "PAYMENT_NOT_FINISHED",
        "The payment has no final status, so its review must stay open.",
        ErrorType.BusinessRule);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "Someone else changed this at the same time. Try again.", ErrorType.Conflict);
}
