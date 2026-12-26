namespace AlvorPay.BuildingBlocks.Domain.Results;

public enum ErrorType
{
    Validation,
    BusinessRule,
    NotFound,
    Conflict,
    Forbidden,
    Unauthenticated,
}
