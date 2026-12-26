using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Application.Refunds;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CreateRefundEndpoint(CreateRefundHandler handler) : Endpoint<CreateRefundRequest, RefundView>
{
    public override void Configure()
    {
        Post("payments/{id:guid}/refunds");
        Permissions(MerchantPermissions.RefundsWrite);
        Description(builder => builder
            .Accepts<CreateRefundRequest>("application/json")
            .Produces<RefundView>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity), clearDefaults: true);
        Summary(summary =>
        {
            summary.Summary = "Refund a payment, fully or in part";
            summary.Description =
                "Records the refund and answers at once with the status PENDING. Read it later to learn the outcome.";
        });
    }

    public override async Task HandleAsync(CreateRefundRequest req, CancellationToken ct)
    {
        Guid applicationId = User.GetApplicationId();
        CreateRefund command = req.ToCommand(
            applicationId,
            Actor.Application(applicationId, HttpContext.GetClientAddress()),
            Activity.Current?.TraceId.ToString());
        await Send.ResultAsync((await handler.HandleAsync(command, ct))
            .ToHttpResult(HttpContext, refund => $"/api/v1/refunds/{refund.Id}"));
    }
}
