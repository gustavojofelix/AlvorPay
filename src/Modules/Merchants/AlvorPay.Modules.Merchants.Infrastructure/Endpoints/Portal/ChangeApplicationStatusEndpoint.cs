using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Applications;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class ChangeApplicationStatusEndpoint(ApplicationAdministration administration)
    : Endpoint<ChangeApplicationStatusRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}/applications/{applicationId:guid}/status");
        Permissions(MerchantPermissions.ApplicationsWrite);
        Summary(summary => summary.Summary = "Turn an application and its keys off or on");
    }

    public override async Task HandleAsync(ChangeApplicationStatusRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.SetActiveAsync(
            req.ApplicationId, req.Status == "ACTIVE", HttpContext.GetActor(), ct)).ToHttpResult());
}
