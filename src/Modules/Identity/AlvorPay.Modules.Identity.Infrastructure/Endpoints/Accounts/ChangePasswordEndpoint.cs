using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.Accounts;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class ChangePasswordEndpoint(PasswordHandler handler) : Endpoint<ChangePasswordRequest>
{
    public override void Configure()
    {
        Put("auth/password");
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Change your password and end your other sessions");
    }

    public override async Task HandleAsync(ChangePasswordRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.ChangeAsync(
            User.GetUserId(),
            User.GetSessionId(),
            req.CurrentPassword!,
            req.NewPassword!,
            HttpContext.GetClientAddress(),
            ct)).ToHttpResult());
}
