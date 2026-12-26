using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.SignIn;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class ConfirmSecondFactorEndpoint(SecondFactorHandler handler)
    : Endpoint<ConfirmSecondFactorRequest, SignInResponse>
{
    public override void Configure()
    {
        Post("auth/second-factor");
        Options(builder => builder
            .WithMetadata(new AllowIncompleteSessionAttribute(), new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Finish signing in with an authenticator or recovery code");
    }

    public override async Task HandleAsync(ConfirmSecondFactorRequest req, CancellationToken ct)
    {
        Result<StartedSession> result =
            await handler.ConfirmAsync(User.GetSessionId(), req.Code!, HttpContext.GetClientAddress(), ct);
        if (!result.IsSuccess)
        {
            await Send.ResultAsync(result.Error.ToHttpResult());
            return;
        }

        HttpContext.Response.Headers.CacheControl = "no-store";
        SessionCookies.Write(HttpContext, result.Value.Token);
        await Send.OkAsync(SignInResponse.From(result.Value), ct);
    }
}
