using AlvorPay.BuildingBlocks.Domain.Results;
using FluentValidation;
using FluentValidation.Results;

namespace AlvorPay.Modules.Merchants.Application;

internal static class ValidationExtensions
{
    /// <returns>The problems found, or null when the request is valid.</returns>
    public static Error? Check<T>(this IValidator<T> validator, T request)
    {
        ValidationResult result = validator.Validate(request);
        return result.IsValid
            ? null
            : new Error(
                "VALIDATION_FAILED",
                string.Join(' ', result.Errors.Select(failure => failure.ErrorMessage)),
                ErrorType.Validation);
    }
}
