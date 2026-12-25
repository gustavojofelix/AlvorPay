using AlvorPay.BuildingBlocks.Hosting;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.AddTelemetry("alvorpay-worker");
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddRabbitMqMessaging(builder.Configuration);

builder.Services.AddMerchantsPersistence();
builder.Services.AddOutboxDispatcher<MerchantsDbContext>();

builder.Services.AddAuditModule();
builder.Services.AddAuditConsumers();

// The worker serves HTTP only for health checks.
WebApplication app = builder.Build();
app.MapHealthEndpoints();
await app.RunAsync();
