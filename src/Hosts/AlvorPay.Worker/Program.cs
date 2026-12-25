using AlvorPay.BuildingBlocks.Hosting;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.AddTelemetry("alvorpay-worker");
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddRabbitMqMessaging(builder.Configuration);

builder.Services.AddMerchantsPersistence();
builder.Services.AddOutboxDispatcher<MerchantsDbContext>();
builder.Services.AddMessagingCleanup<MerchantsDbContext>();

builder.Services.AddProvidersModule(builder.Configuration, builder.Environment);
builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddPaymentProcessing();
builder.Services.AddOutboxDispatcher<PaymentsDbContext>();
builder.Services.AddMessagingCleanup<PaymentsDbContext>();

builder.Services.AddWebhooksModule(builder.Configuration);
builder.Services.AddWebhookSending(builder.Configuration);
builder.Services.AddWebhookProcessing();
builder.Services.AddOutboxDispatcher<WebhooksDbContext>();
builder.Services.AddMessagingCleanup<WebhooksDbContext>();

builder.Services.AddAuditModule();
builder.Services.AddAuditConsumers();
builder.Services.AddMessagingCleanup<AuditDbContext>();

// The worker serves HTTP only for health checks.
WebApplication app = builder.Build();
app.MapHealthEndpoints();
await app.RunAsync();
