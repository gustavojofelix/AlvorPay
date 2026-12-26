using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

public sealed class ChangeAvailabilityEndpoint(
    ProvidersDbContext context,
    Outbox<ProvidersDbContext> outbox,
    IPaymentProviders providers,
    TimeProvider timeProvider) : Endpoint<ChangeAvailabilityRequest>
{
    // The audit log identifies resources by a UUID, and a provider has only a code.
    private static readonly Guid NoResourceId = Guid.Empty;

    private static readonly Error NotFound = new(
        "PROVIDER_NOT_FOUND", "This deployment has no such provider.", ErrorType.NotFound);

    public override void Configure()
    {
        Put("admin/providers/{code}/availability");
        Permissions(PlatformPermissions.ProvidersWrite);
        Summary(summary =>
        {
            summary.Summary = "Turn a provider off or on for new payments";
            summary.Description = "Existing payments continue, because their outcome must still be found out.";
        });
    }

    public override async Task HandleAsync(ChangeAvailabilityRequest req, CancellationToken ct)
    {
        if (providers.Find(req.Code) is null)
        {
            await Send.ResultAsync(NotFound.ToHttpResult());
            return;
        }

        bool isEnabled = req.IsEnabled is true;
        DateTimeOffset now = timeProvider.GetUtcNow();
        ProviderSetting? setting = await context.Settings.SingleOrDefaultAsync(row => row.Code == req.Code, ct);
        if (setting is null)
        {
            setting = new ProviderSetting { Code = req.Code, IsEnabled = isEnabled, UpdatedAt = now };
            context.Add(setting);
        }

        setting.IsEnabled = isEnabled;
        setting.Note = req.Note;
        setting.UpdatedAt = now;
        outbox.Record(
            Actor.User(User.GetUserId(), HttpContext.GetClientAddress()),
            isEnabled ? "provider.enabled" : "provider.disabled",
            "provider",
            NoResourceId,
            merchantId: null,
            now,
            new Dictionary<string, string> { ["code"] = req.Code });
        await context.SaveChangesAsync(ct);
        await Send.NoContentAsync(ct);
    }
}
