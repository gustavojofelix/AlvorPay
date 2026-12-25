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
