using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.Metadata;

namespace AlvorPay.Api;

/// <summary>
/// Clients differ in whether they name a content type when they send nothing. An endpoint that needs a body
/// answers with a validation error either way, and any other endpoint works either way.
/// </summary>
internal sealed class EmptyBodyMiddleware(RequestDelegate next)
{
    private const string Json = "application/json";

    public Task InvokeAsync(HttpContext context)
    {
        if (context.Features.Get<IHttpRequestBodyDetectionFeature>() is { CanHaveBody: false }
            && context.GetEndpoint() is { } endpoint)
        {
            bool needsBody = endpoint.Metadata.GetOrderedMetadata<IAcceptsMetadata>()
                .Any(metadata => metadata.ContentTypes.Contains(Json) && !metadata.ContentTypes.Contains("*/*"));
            context.Request.ContentType = needsBody ? Json : null;
        }

        return next(context);
    }
}
