using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.SignIn;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class SignOutEndpoint(SignOutHandler handler) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("auth/sign-out");
        Options(builder => builder.WithMetadata(new AllowIncompleteSessionAttribute()));
        Summary(summary => summary.Summary = "End the current session");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Result result = await handler.HandleAsync(User.GetSessionId(), HttpContext.GetClientAddress(), ct);
        if (result.IsSuccess)
        {
            SessionCookies.Clear(HttpContext);
        }

        await Send.ResultAsync(result.ToHttpResult());
    }
}
