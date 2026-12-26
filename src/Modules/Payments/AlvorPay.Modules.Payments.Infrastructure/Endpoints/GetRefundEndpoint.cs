using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class GetRefundEndpoint(PaymentsDbContext context) : Endpoint<GetRefundRequest, RefundView>
{
    public override void Configure()
    {
        Get("refunds/{id:guid}");
        Permissions(MerchantPermissions.RefundsRead);
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "Get a refund");
    }

    public override async Task HandleAsync(GetRefundRequest req, CancellationToken ct)
    {
        Guid applicationId = User.GetApplicationId();
        Refund? refund = await context.Refunds.AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == req.Id && row.ApplicationId == applicationId, ct);
        await Send.ResultAsync(refund is null
            ? PaymentErrors.RefundNotFound.ToHttpResult()
            : TypedResults.Ok(RefundView.From(refund)));
    }
}
