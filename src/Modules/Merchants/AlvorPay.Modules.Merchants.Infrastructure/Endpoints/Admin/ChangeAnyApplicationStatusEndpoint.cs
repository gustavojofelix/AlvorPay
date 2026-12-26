using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Applications;
using AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangeAnyApplicationStatusEndpoint(ApplicationAdministration administration)
    : Endpoint<ChangeApplicationStatusRequest>
{
    public override void Configure()
    {
        Put("admin/applications/{applicationId:guid}/status");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Turn an application of any merchant and its keys off or on");
    }

    public override async Task HandleAsync(ChangeApplicationStatusRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.SetActiveAsync(
            req.ApplicationId, req.Status == "ACTIVE", HttpContext.GetActor(), ct)).ToHttpResult());
}
