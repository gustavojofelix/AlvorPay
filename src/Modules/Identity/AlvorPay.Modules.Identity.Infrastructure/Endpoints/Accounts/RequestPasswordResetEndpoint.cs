using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Identity.Application.Accounts;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class RequestPasswordResetEndpoint(PasswordHandler handler) : Endpoint<EmailRequest>
{
    public override void Configure()
    {
        Post("auth/password-reset-requests");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Ask for a link to choose a new password");
    }

    public override async Task HandleAsync(EmailRequest req, CancellationToken ct)
    {
        await handler.RequestResetAsync(req.Email!, ct);
        // The same answer for every address, so that nobody can test who has an account.
        await Send.ResultAsync(TypedResults.Accepted((string?)null));
    }
}
