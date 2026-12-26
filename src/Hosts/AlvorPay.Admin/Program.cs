using AlvorPay.Admin;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Payments.Infrastructure;
using AlvorPay.Modules.Providers.Infrastructure;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// The arguments are commands, not settings, so they are kept out of the configuration.
HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    DisableDefaults = true,
});
builder.Configuration.AddEnvironmentVariables();
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace)
    .SetMinimumLevel(LogLevel.Warning);
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddMerchantsModule(builder.Configuration);
builder.Services.AddProvidersPersistence();
builder.Services.AddPaymentsAdministration();
builder.Services.AddWebhooksModule(builder.Configuration);
builder.Services.AddModuleDbContext<ReconciliationDbContext>(ReconciliationDbContext.SchemaName);
builder.Services.AddModuleDbContext<BillingDbContext>(BillingDbContext.SchemaName);
builder.Services.AddAuditModule();
builder.Services.AddSingleton<DatabaseMigrator>();
builder.Services.AddSingleton<AdminCommands>();

using IHost host = builder.Build();
using CancellationTokenSource stop = new();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    stop.Cancel();
};
return await host.Services.GetRequiredService<AdminCommands>()
    .RunAsync(args, Console.Out, Console.Error, stop.Token);
