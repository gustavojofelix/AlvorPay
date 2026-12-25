using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <summary>Lets a developer check a key and see which application it belongs to.</summary>
public sealed class GetCurrentApplication(MerchantsDbContext context)
    : EndpointWithoutRequest<CurrentApplicationResponse>
{
    public override void Configure()
    {
        Get("applications/current");
        Summary(summary =>
        {
            summary.Summary = "Get the current application";
            summary.Description = "Returns the application and merchant that the API key belongs to.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Guid applicationId = User.GetApplicationId();
        CurrentApplicationResponse? response = await context.Applications
            .Where(application => application.Id == applicationId)
            .Join(
                context.Merchants,
                application => application.MerchantId,
                merchant => merchant.Id,
                (application, merchant) => new { application.Id, application.Name, Merchant = merchant })
            .AsNoTracking()
            .Select(row => new CurrentApplicationResponse(
                row.Id,
                row.Name,
                new CurrentMerchantResponse(
                    row.Merchant.Id,
                    row.Merchant.Name,
                    row.Merchant.Status.ToString().ToUpperInvariant(),
                    row.Merchant.PaymentMethods)))
            .SingleOrDefaultAsync(ct);

        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
