using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Reconciliation.Domain;

public static class ReconciliationErrors
{
    public static readonly Error NoStatements = new(
        "PROVIDER_STATEMENTS_NOT_AVAILABLE",
        "This deployment has no provider with this code that issues statements.",
        ErrorType.BusinessRule);

    public static readonly Error DayNotOver =
        new("DAY_NOT_OVER", "Only a day that is over can be compared.", ErrorType.Validation);

    public static readonly Error AlreadyRunning = new(
        "RECONCILIATION_ALREADY_RUNNING",
        "This day is already being compared. Wait for the result.",
        ErrorType.Conflict);

    public static readonly Error BatchNotFound =
        new("BATCH_NOT_FOUND", "There is no batch with this ID.", ErrorType.NotFound);

    public static readonly Error ItemNotFound =
        new("ITEM_NOT_FOUND", "There is no item with this ID.", ErrorType.NotFound);

    public static readonly Error ItemNotOpen = new(
        "ITEM_NOT_OPEN", "Only an open discrepancy can be resolved.", ErrorType.BusinessRule);

    public static readonly Error InvalidResolution = new(
        "INVALID_RESOLUTION",
        $"Explain in 1 to {ReconciliationItem.MaxResolutionLength} characters what was found and done.",
        ErrorType.Validation);

    public static readonly Error ConcurrentChange =
        new("CONCURRENT_CHANGE", "Someone else changed this at the same time. Try again.", ErrorType.Conflict);
}
