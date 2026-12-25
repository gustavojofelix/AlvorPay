using AlvorPay.BuildingBlocks.Hosting;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.AddTelemetry("alvorpay-api");
builder.Services.AddApiProblemDetails();

// The API writes to the outbox and never contacts RabbitMQ, so a broker outage does not stop it.
builder.Services.AddPostgres(builder.Configuration);

WebApplication app = builder.Build();
app.UseApiProblemDetails();
app.MapHealthEndpoints();
await app.RunAsync();
