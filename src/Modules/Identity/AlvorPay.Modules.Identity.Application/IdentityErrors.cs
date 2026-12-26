using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Identity.Application;

public static class IdentityErrors
{
    /// <summary>The same for a wrong password, an unknown address and a locked or disabled account.</summary>
    public static readonly Error SignInFailed = new(
        "SIGN_IN_FAILED",
        "The email address or password is wrong, or the account is locked for a while.",
        ErrorType.Unauthenticated);

    public static readonly Error CodeInvalid =
        new("CODE_INVALID", "The code is wrong or was already used.", ErrorType.Unauthenticated);

    public static readonly Error SecondFactorAlreadySet = new(
        "SECOND_FACTOR_ALREADY_SET", "An authenticator app is already set up.", ErrorType.Conflict);

    public static readonly Error SecondFactorNotSet =
        new("SECOND_FACTOR_NOT_SET", "Set up an authenticator app first.", ErrorType.BusinessRule);

    public static readonly Error LinkInvalid =
        new("LINK_INVALID", "The link has expired or was already used.", ErrorType.BusinessRule);

    public static readonly Error UserNotFound =
        new("USER_NOT_FOUND", "The user does not exist.", ErrorType.NotFound);

    public static readonly Error MemberNotFound =
        new("MEMBER_NOT_FOUND", "The merchant has no such member.", ErrorType.NotFound);

    public static readonly Error AlreadyMember =
        new("ALREADY_MEMBER", "This person already belongs to the merchant.", ErrorType.Conflict);

    public static readonly Error OwnerRequired = new(
        "OWNER_REQUIRED", "Only an owner can appoint, change or remove an owner.", ErrorType.Forbidden);

    public static readonly Error LastOwner =
        new("LAST_OWNER", "A merchant needs at least one owner.", ErrorType.BusinessRule);

    public static readonly Error LastAdministrator = new(
        "LAST_ADMINISTRATOR", "The platform needs at least one active administrator.", ErrorType.BusinessRule);

    public static readonly Error OwnAccount =
        new("OWN_ACCOUNT", "Ask another administrator to change your own access.", ErrorType.BusinessRule);

    public static readonly Error AlreadyStaff =
        new("ALREADY_STAFF", "This person already has a staff role.", ErrorType.Conflict);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "Someone else changed this at the same time. Try again.", ErrorType.Conflict);

    public static Error Invalid(string description) =>
        new("VALIDATION_FAILED", description, ErrorType.Validation);

    public static Error WeakPassword(string description) =>
        new("PASSWORD_NOT_ACCEPTED", description, ErrorType.Validation);
}
