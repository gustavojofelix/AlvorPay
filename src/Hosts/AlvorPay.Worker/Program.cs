using AlvorPay.BuildingBlocks.Hosting;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.AddTelemetry("alvorpay-worker");
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddRabbitMqMessaging(builder.Configuration);

// The worker serves HTTP only for health checks. Modules add their dispatchers and consumers here.
WebApplication app = builder.Build();
app.MapHealthEndpoints();
await app.RunAsync();
