using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Creation;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

/// <summary>Lets a signed-in member try the API without a key in the browser. It does not exist where money is real.</summary>
public sealed class CreateTestPaymentEndpoint(CreatePaymentHandler handler, PaymentOptions options)
    : Endpoint<CreateTestPaymentRequest, PaymentView>
{
    private static readonly Error SandboxOnly = new(
        "SANDBOX_ONLY", "Test payments exist only in the sandbox.", ErrorType.Forbidden);

    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/test-payments");
        Permissions(MerchantPermissions.PaymentsWrite);
        Description(builder => builder
            .Accepts<CreateTestPaymentRequest>("application/json")
            .Produces<PaymentView>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity), clearDefaults: true);
        Summary(summary => summary.Summary = "Create a test payment, in the sandbox only");
    }

    public override async Task HandleAsync(CreateTestPaymentRequest req, CancellationToken ct)
    {
        if (!options.AllowsTestPayments)
        {
            await Send.ResultAsync(SandboxOnly.ToHttpResult());
            return;
        }

        CreatePayment command =
            req.ToCommand(req.MerchantId, req.ApplicationId, Activity.Current?.TraceId.ToString());
        await Send.ResultAsync((await handler.HandleAsync(command, ct)).ToHttpResult(
            HttpContext, payment => $"/api/v1/portal/merchants/{req.MerchantId}/payments/{payment.Id}"));
    }
}
