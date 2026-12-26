using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Billing.Domain;

public static class BillingErrors
{
    public static readonly Error InvalidPlan = new(
        "INVALID_PLAN",
        $"The code needs 1 to {Plan.MaxCodeLength} capital letters, digits, hyphens or underscores, the name 1 to "
            + $"{Plan.MaxNameLength} characters, and the amounts must not be negative.",
        ErrorType.Validation);

    public static readonly Error PlanCodeTaken =
        new("PLAN_CODE_TAKEN", "Another plan has this code.", ErrorType.Conflict);

    public static readonly Error PlanNotFound =
        new("PLAN_NOT_FOUND", "There is no plan with this ID.", ErrorType.NotFound);

    public static readonly Error PlanRetired =
        new("PLAN_RETIRED", "The plan accepts no new subscriptions.", ErrorType.BusinessRule);

    public static readonly Error MerchantNotFound =
        new("MERCHANT_NOT_FOUND", "The merchant does not exist.", ErrorType.NotFound);

    public static readonly Error InvalidStart = new(
        "INVALID_SUBSCRIPTION_START",
        "A subscription can start up to 31 days ago, and not before the previous one ends.",
        ErrorType.Validation);

    public static readonly Error AlreadySubscribed = new(
        "ALREADY_SUBSCRIBED", "The merchant has a subscription. Cancel it first.", ErrorType.Conflict);

    public static readonly Error SubscriptionNotFound =
        new("SUBSCRIPTION_NOT_FOUND", "There is no subscription with this ID.", ErrorType.NotFound);

    public static readonly Error AlreadyCancelled =
        new("SUBSCRIPTION_ALREADY_CANCELLED", "The subscription is cancelled already.", ErrorType.BusinessRule);

    public static readonly Error InvoiceNotFound =
        new("INVOICE_NOT_FOUND", "There is no invoice with this ID.", ErrorType.NotFound);

    public static readonly Error InvalidPeriod =
        new("INVALID_PERIOD", "The period must end after it starts.", ErrorType.Validation);

    public static readonly Error InvalidLine = new(
        "INVALID_INVOICE_LINE",
        $"A line needs a description of up to {InvoiceLine.MaxDescriptionLength} characters, a quantity from 1 and "
            + $"amounts that are not negative. An invoice has up to {Invoice.MaxLines} lines.",
        ErrorType.Validation);

    public static readonly Error InvoiceNotDraft =
        new("INVOICE_NOT_DRAFT", "Only a draft can be changed or issued.", ErrorType.BusinessRule);

    public static readonly Error InvoiceIncomplete = new(
        "INVOICE_INCOMPLETE", "It needs at least one line and a due date that is not over.", ErrorType.BusinessRule);

    public static readonly Error InvoiceNotIssued =
        new("INVOICE_NOT_ISSUED", "Only an issued invoice can be paid.", ErrorType.BusinessRule);

    public static readonly Error InvoiceNotCancellable = new(
        "INVOICE_NOT_CANCELLABLE", "A paid or cancelled invoice cannot be cancelled.", ErrorType.BusinessRule);

    public static readonly Error InvalidNote = new(
        "INVALID_NOTE", $"Write 1 to {InvoiceEvent.MaxNoteLength} characters.", ErrorType.Validation);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "Someone else changed this at the same time. Try again.", ErrorType.Conflict);
}
