using AlvorPay.BuildingBlocks.Hosting;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Infrastructure;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Infrastructure;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Infrastructure;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.AddTelemetry("alvorpay-worker");
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddRabbitMqMessaging(builder.Configuration);

builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddIdentityEmails(builder.Configuration, builder.Environment);
builder.Services.AddIdentityProcessing();
builder.Services.AddOutboxDispatcher<IdentityDbContext>();
builder.Services.AddMessagingCleanup<IdentityDbContext>();

builder.Services.AddMerchantsPersistence();
builder.Services.AddOutboxDispatcher<MerchantsDbContext>();
builder.Services.AddMessagingCleanup<MerchantsDbContext>();

builder.Services.AddProvidersModule(builder.Configuration, builder.Environment);
builder.Services.AddOutboxDispatcher<ProvidersDbContext>();
builder.Services.AddMessagingCleanup<ProvidersDbContext>();

builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddPaymentProcessing();
builder.Services.AddOutboxDispatcher<PaymentsDbContext>();
builder.Services.AddMessagingCleanup<PaymentsDbContext>();

builder.Services.AddWebhooksModule(builder.Configuration);
builder.Services.AddWebhookSending(builder.Configuration);
builder.Services.AddWebhookProcessing();
builder.Services.AddOutboxDispatcher<WebhooksDbContext>();
builder.Services.AddMessagingCleanup<WebhooksDbContext>();

builder.Services.AddReconciliationModule();
builder.Services.AddReconciliationProcessing();
builder.Services.AddOutboxDispatcher<ReconciliationDbContext>();
builder.Services.AddMessagingCleanup<ReconciliationDbContext>();

builder.Services.AddBillingModule();
builder.Services.AddBillingProcessing();
builder.Services.AddOutboxDispatcher<BillingDbContext>();
builder.Services.AddMessagingCleanup<BillingDbContext>();

builder.Services.AddAuditModule();
builder.Services.AddAuditConsumers();
builder.Services.AddMessagingCleanup<AuditDbContext>();

builder.Services.AddHealthChecks().AddCheck<ProcessingHealthCheck>("processing", tags: ["ready"]);

// The worker serves HTTP only for health checks.
WebApplication app = builder.Build();
app.MapHealthEndpoints();
await app.RunAsync();
