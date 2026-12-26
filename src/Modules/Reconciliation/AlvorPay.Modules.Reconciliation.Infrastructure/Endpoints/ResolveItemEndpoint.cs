using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Reconciliation.Application;
using FastEndpoints;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ResolveItemEndpoint(ReconciliationAdministration administration) : Endpoint<ResolveItemRequest>
{
    public override void Configure()
    {
        Post("admin/reconciliation/items/{id:guid}/resolution");
        Permissions(PlatformPermissions.ReconciliationWrite);
        Summary(summary =>
        {
            summary.Summary = "Explain a discrepancy";
            summary.Description = "It never changes the payment, whose status follows the provider only.";
        });
    }

    public override async Task HandleAsync(ResolveItemRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ResolveAsync(
            req.Id, req.Resolution!, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct))
            .ToHttpResult());
}
