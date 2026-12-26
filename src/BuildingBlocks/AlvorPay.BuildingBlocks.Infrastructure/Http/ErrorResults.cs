using AlvorPay.BuildingBlocks.Domain.Results;
using Microsoft.AspNetCore.Http;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace AlvorPay.BuildingBlocks.Infrastructure.Http;

/// <summary>Turns expected errors into problem details, as docs/api/api-conventions.md describes.</summary>
public static class ErrorResults
{
    /// <summary>204 for success, or the problem details of the error.</summary>
    public static IResult ToHttpResult(this Result result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.IsSuccess ? HttpResults.NoContent() : result.Error.ToHttpResult();
    }

    public static IResult ToHttpResult(this Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        int status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthenticated => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status422UnprocessableEntity,
        };
        return HttpResults.Problem(
            detail: error.Description,
            statusCode: status,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }
}
