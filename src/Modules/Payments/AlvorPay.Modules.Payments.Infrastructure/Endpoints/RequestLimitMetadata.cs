using Microsoft.AspNetCore.Http.Metadata;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>Makes the server refuse a larger body before anyone reads it.</summary>
internal sealed class RequestLimitMetadata(long maxBytes) : IRequestSizeLimitMetadata
{
    public long? MaxRequestBodySize => maxBytes;
}
