using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application.Creation;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

internal static class IdempotentResults
{
    /// <summary>201 with what was created, now or by an earlier request with the same key.</summary>
    public static IResult ToHttpResult<T>(
        this Result<IdempotentAnswer<T>> result,
        HttpContext context,
        Func<T, string> getLocation)
    {
        if (!result.IsSuccess)
        {
            return result.Error.ToHttpResult();
        }

        if (result.Value.IsReplay)
        {
            context.Response.Headers["Idempotency-Replayed"] = "true";
        }

        return TypedResults.Created(getLocation(result.Value.Value), result.Value.Value);
    }
}
