using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.SignIn;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed class PrepareAuthenticatorEndpoint(SecondFactorHandler handler)
    : EndpointWithoutRequest<AuthenticatorKeyResponse>
{
    public override void Configure()
    {
        Post("auth/second-factor/setup");
        Options(builder => builder.WithMetadata(new AllowIncompleteSessionAttribute()));
        Summary(summary => summary.Summary = "Get a key for an authenticator app, if none is set up");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Result<string> result = await handler.PrepareAsync(User.GetSessionId(), ct);
        if (!result.IsSuccess)
        {
            await Send.ResultAsync(result.Error.ToHttpResult());
            return;
        }

        HttpContext.Response.Headers.CacheControl = "no-store";
        await Send.OkAsync(
            new AuthenticatorKeyResponse(
                result.Value, $"otpauth://totp/AlvorPay?secret={result.Value}&issuer=AlvorPay"),
            ct);
    }
}
