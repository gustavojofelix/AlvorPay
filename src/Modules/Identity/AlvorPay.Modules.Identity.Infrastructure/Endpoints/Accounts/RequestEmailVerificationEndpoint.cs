using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.Accounts;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class RequestEmailVerificationEndpoint(ProfileHandler handler) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("auth/email-verification-requests");
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Ask for a link to verify your email address");
    }

    public override async Task HandleAsync(CancellationToken ct) =>
        await Send.ResultAsync((await handler.RequestVerificationAsync(User.GetUserId(), ct)).ToHttpResult());
}
