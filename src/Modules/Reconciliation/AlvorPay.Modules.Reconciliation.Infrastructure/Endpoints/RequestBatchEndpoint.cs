using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Reconciliation.Application;
using AlvorPay.Modules.Reconciliation.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class RequestBatchEndpoint(ReconciliationAdministration administration)
    : Endpoint<RequestBatchRequest, BatchResponse>
{
    public override void Configure()
    {
        Post("admin/reconciliation/batches");
        Permissions(PlatformPermissions.ReconciliationWrite);
        Description(builder => builder.Produces<BatchResponse>(StatusCodes.Status202Accepted));
        Summary(summary =>
        {
            summary.Summary = "Compare a day with the provider's statement";
            summary.Description = "The worker does it soon. Repeating a day replaces the earlier result.";
        });
    }

    public override async Task HandleAsync(RequestBatchRequest req, CancellationToken ct)
    {
        Result<ReconciliationBatch> result = await administration.RequestAsync(
            req.Provider!, req.Day!.Value, Actor.User(User.GetUserId(), HttpContext.GetClientAddress()), ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Json(BatchResponse.From(result.Value), statusCode: StatusCodes.Status202Accepted)
            : result.Error.ToHttpResult());
    }
}
