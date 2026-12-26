using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Webhooks.Application.Administration;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Admin;

public sealed class ResendAnyDeliveryEndpoint(WebhookAdministration administration) : Endpoint<DeliveryRequest>
{
    public override void Configure()
    {
        Post("admin/webhook-deliveries/{id:guid}/retry");
        Permissions(PlatformPermissions.WebhooksWrite);
        Description(
            builder => builder.Accepts<DeliveryRequest>().Produces(StatusCodes.Status204NoContent),
            clearDefaults: true);
        Summary(summary => summary.Summary = "Send a given-up webhook of any merchant again");
    }

    public override async Task HandleAsync(DeliveryRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.SendAgainAsync(
            req.Id, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct)).ToHttpResult());
}
