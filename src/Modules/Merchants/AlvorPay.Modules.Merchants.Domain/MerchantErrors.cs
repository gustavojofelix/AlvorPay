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

    public static readonly Error VerifiedDetailsLocked = new(
        "VERIFIED_DETAILS_LOCKED",
        "The legal name and tax number cannot change after verification was requested. Ask Alvor.",
        ErrorType.BusinessRule);

    public static readonly Error VerificationAlreadyRequested = new(
        "VERIFICATION_ALREADY_REQUESTED", "Verification was already requested.", ErrorType.Conflict);

    public static readonly Error VerificationNotRequested = new(
        "VERIFICATION_NOT_REQUESTED", "The merchant has no open verification request.", ErrorType.BusinessRule);

    public static readonly Error ProfileIncomplete = new(
        "PROFILE_INCOMPLETE",
        "Fill in the legal name, tax number, address and contact details first.",
        ErrorType.BusinessRule);

    public static readonly Error InvalidNote = new(
        "INVALID_NOTE",
        $"A rejection needs a reason, and a note has at most {Merchant.MaxNoteLength} characters.",
        ErrorType.Validation);

    public static readonly Error InvalidLimits = new(
        "INVALID_LIMITS",
        "Limits must be greater than zero, and the smallest payment, largest payment and daily amount must "
            + "be in ascending order.",
        ErrorType.Validation);

    public static readonly Error InvalidApplication = new(
        "INVALID_APPLICATION",
        $"The name needs 1 to {Application.MaxNameLength} characters and the description at most "
            + $"{Application.MaxDescriptionLength}.",
        ErrorType.Validation);

    public static readonly Error ApplicationDisabled = new(
        "APPLICATION_DISABLED", "The application is turned off.", ErrorType.BusinessRule);

    public static readonly Error InvalidScopes = new(
        "INVALID_SCOPES", "Choose at least one scope that an API key can have.", ErrorType.Validation);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "The data changed at the same time. Try again.", ErrorType.Conflict);
}
