using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

public sealed class ListProvidersEndpoint(ProvidersDbContext context, IPaymentProviders providers)
    : EndpointWithoutRequest<IReadOnlyList<ProviderResponse>>
{
    public override void Configure()
    {
        Get("admin/providers");
        Permissions(PlatformPermissions.ProvidersRead);
        Summary(summary => summary.Summary = "List working and planned payment providers");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Dictionary<string, ProviderSetting> settings =
            await context.Settings.AsNoTracking().ToDictionaryAsync(row => row.Code, ct);
        Dictionary<string, ProviderHealth> health =
            await context.Health.AsNoTracking().ToDictionaryAsync(row => row.Code, ct);
        await Send.OkAsync(
            [
                .. ProviderCatalogue.All.Select(known => Describe(
                    known, settings.GetValueOrDefault(known.Code), health.GetValueOrDefault(known.Code))),
            ],
            ct);
    }

    private ProviderResponse Describe(KnownProvider known, ProviderSetting? setting, ProviderHealth? health)
    {
        ProviderDescription? adapter = providers.Find(known.Code);
        return new ProviderResponse(
            known.Code,
            known.Name,
            known.Readiness.ToText(),
            known.Note,
            adapter is not null,
            adapter is not null && setting is not { IsEnabled: false },
            setting is { IsEnabled: false } ? setting.Note : null,
            known.Methods,
            [.. known.Methods.Where(method => providers.FindForMethod(method)?.Code == known.Code)],
            adapter?.Capabilities,
            health?.Status ?? "UNKNOWN",
            health?.LastAnswerAt,
            health?.LastFaultAt);
    }
}
