using System.Diagnostics;
using FluentValidation.Results;

namespace AlvorPay.Api;

/// <summary>Reports every invalid field at once, in the same format as other errors.</summary>
internal static class ValidationProblems
{
    // What FastEndpoints calls a body that is not valid JSON.
    private const string UnreadableBody = "SerializerErrors";

    public static object Create(List<ValidationFailure> failures, HttpContext context, int statusCode) =>
        new HttpValidationProblemDetails(failures
            .GroupBy(failure => failure.PropertyName == UnreadableBody ? "body" : failure.PropertyName)
            .ToDictionary(field => field.Key, field => field.Select(failure => failure.ErrorMessage).ToArray()))
        {
            Status = statusCode,
            Title = "The request is invalid.",
            Extensions =
            {
                ["code"] = "VALIDATION_FAILED",
                ["traceId"] = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier,
            },
        };
}
