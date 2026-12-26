using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Applications;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class UpdateApplicationEndpoint(ApplicationAdministration administration)
    : Endpoint<UpdateApplicationRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}/applications/{applicationId:guid}");
        Permissions(MerchantPermissions.ApplicationsWrite);
        Summary(summary => summary.Summary = "Change an application");
    }

    public override async Task HandleAsync(UpdateApplicationRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.UpdateAsync(
            req.ApplicationId,
            req.Name ?? string.Empty,
            req.Description,
            req.PaymentMethods ?? [],
            HttpContext.GetActor(),
            ct)).ToHttpResult());
}
