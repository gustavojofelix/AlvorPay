using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Application.Refunds;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class RefundMerchantPaymentEndpoint(CreateRefundHandler handler)
    : Endpoint<CreateRefundRequest, RefundView>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/payments/{id:guid}/refunds");
        Permissions(MerchantPermissions.RefundsWrite);
        Description(builder => builder
            .Accepts<CreateRefundRequest>("application/json")
            .Produces<RefundView>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity), clearDefaults: true);
        Summary(summary => summary.Summary = "Refund a payment of a merchant, fully or in part");
    }

    public override async Task HandleAsync(CreateRefundRequest req, CancellationToken ct)
    {
        CreateRefund command = req.ToCommand(
            applicationId: null,
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            Activity.Current?.TraceId.ToString());
        await Send.ResultAsync((await handler.HandleAsync(command, ct))
            .ToHttpResult(HttpContext, refund => $"{HttpContext.Request.Path}#{refund.Id}"));
    }
}
