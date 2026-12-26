using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.Accounts;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class AcceptInvitationEndpoint(PasswordHandler handler) : Endpoint<LinkPasswordRequest>
{
    public override void Configure()
    {
        Post("auth/invitations/accept");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Summary(summary => summary.Summary = "Accept an invitation by choosing a password");
    }

    public override async Task HandleAsync(LinkPasswordRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.UseLinkAsync(
            LinkPurpose.Invitation, req.Token!, req.Password!, HttpContext.GetClientAddress(), ct)).ToHttpResult());
}
