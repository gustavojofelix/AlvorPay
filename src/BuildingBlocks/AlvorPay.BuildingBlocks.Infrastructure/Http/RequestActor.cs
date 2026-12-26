using Microsoft.AspNetCore.Http;

namespace AlvorPay.BuildingBlocks.Infrastructure.Http;

public static class RequestActor
{
    /// <summary>The address of the client, for the audit log.</summary>
    public static string? GetClientAddress(this HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Connection.RemoteIpAddress?.ToString();
    }
}
