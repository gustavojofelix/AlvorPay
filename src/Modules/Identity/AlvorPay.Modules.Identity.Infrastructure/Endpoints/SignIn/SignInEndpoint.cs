using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.SignIn;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class SignInEndpoint(SignInHandler handler) : Endpoint<SignInRequest, SignInResponse>
{
    public override void Configure()
    {
        Post("auth/sign-in");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute())
            .ProducesProblem(StatusCodes.Status401Unauthorized));
        Summary(summary => summary.Summary = "Sign in with an email address and password");
    }

    public override async Task HandleAsync(SignInRequest req, CancellationToken ct)
    {
        Result<StartedSession> result =
            await handler.HandleAsync(req.Email!, req.Password!, HttpContext.GetClientAddress(), ct);
        if (!result.IsSuccess)
        {
            await Send.ResultAsync(result.Error.ToHttpResult());
            return;
        }

        SessionCookies.Write(HttpContext, result.Value.Token);
        await Send.OkAsync(SignInResponse.From(result.Value), ct);
    }
}
