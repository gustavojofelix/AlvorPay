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

    public static readonly Error KeyInProgress = new(
        "IDEMPOTENCY_KEY_IN_PROGRESS",
        "A request with this idempotency key is still running. Try again shortly.",
        ErrorType.Conflict);

    public static readonly Error KeyReused = new(
        "IDEMPOTENCY_KEY_REUSED",
        "This idempotency key was already used with a different request.",
        ErrorType.BusinessRule);
}
