using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

internal static class RequestActors
{
    /// <summary>The signed-in person, for the audit log.</summary>
    public static Actor GetActor(this HttpContext context) =>
        Actor.User(context.User.GetUserId(), context.GetClientAddress());
}
