using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.Accounts;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class ResetPasswordEndpoint(PasswordHandler handler) : Endpoint<LinkPasswordRequest>
{
    public override void Configure()
    {
        Post("auth/password-resets");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Choose a new password with the link from an email");
    }

    public override async Task HandleAsync(LinkPasswordRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.UseLinkAsync(
            LinkPurpose.PasswordReset, req.Token!, req.Password!, HttpContext.GetClientAddress(), ct)).ToHttpResult());
}
