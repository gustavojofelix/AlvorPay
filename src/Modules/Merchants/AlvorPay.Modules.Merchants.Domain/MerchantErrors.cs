using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Merchants.Domain;

public static class MerchantErrors
{
    public static readonly Error MerchantNotFound =
        new("MERCHANT_NOT_FOUND", "The merchant does not exist.", ErrorType.NotFound);

    public static readonly Error ApplicationNotFound =
        new("APPLICATION_NOT_FOUND", "The application does not exist.", ErrorType.NotFound);

    public static readonly Error CredentialNotFound =
        new("CREDENTIAL_NOT_FOUND", "The credential does not exist.", ErrorType.NotFound);

    public static readonly Error MerchantSuspended =
        new("MERCHANT_SUSPENDED", "The merchant is suspended.", ErrorType.BusinessRule);

    public static readonly Error TooManyCredentials = new(
        "TOO_MANY_CREDENTIALS",
        $"An application can have {Application.MaxActiveCredentials} active credentials. Revoke one first.",
        ErrorType.BusinessRule);

    public static readonly Error UnknownPaymentMethod = new(
        "UNKNOWN_PAYMENT_METHOD",
        $"Use one of {string.Join(", ", PaymentMethods.All)}.",
        ErrorType.Validation);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "The data changed at the same time. Try again.", ErrorType.Conflict);
}
