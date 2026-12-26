using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Application.Accounts;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class ChangeProfileEndpoint(ProfileHandler handler) : Endpoint<ProfileRequest>
{
    public override void Configure()
    {
        Put("auth/profile");
        Summary(summary => summary.Summary = "Change your name");
    }

    public override async Task HandleAsync(ProfileRequest req, CancellationToken ct) =>
        await Send.ResultAsync(
            (await handler.RenameAsync(User.GetUserId(), req.Name ?? string.Empty, ct)).ToHttpResult());
}
