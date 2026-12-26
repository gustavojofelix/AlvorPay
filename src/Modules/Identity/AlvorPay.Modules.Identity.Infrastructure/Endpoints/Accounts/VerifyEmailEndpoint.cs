using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.Accounts;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class VerifyEmailEndpoint(ProfileHandler handler) : Endpoint<TokenRequest>
{
    public override void Configure()
    {
        Post("auth/email-verifications");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Verify an email address with the link from an email");
    }

    public override async Task HandleAsync(TokenRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.VerifyAsync(req.Token ?? string.Empty, ct)).ToHttpResult());
}
