using System.Text.Json.Serialization;
using AlvorPay.Api;
using AlvorPay.Api.Authentication;
using AlvorPay.Api.HttpSecurity;
using AlvorPay.Api.RateLimiting;
using AlvorPay.BuildingBlocks.Hosting;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure;
using AlvorPay.Modules.Identity.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure;
using AlvorPay.Modules.Payments.Infrastructure;
using AlvorPay.Modules.Providers.Infrastructure;
using AlvorPay.Modules.Reconciliation.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure;
using FastEndpoints;
using FastEndpoints.OpenApi;
using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = HttpSecurityExtensions.MaxRequestBytes;
});
builder.AddTelemetry("alvorpay-api");
builder.Services.AddApiProblemDetails();
builder.Services.AddTrustedProxies(builder.Configuration);

// The API writes to the outbox and never contacts RabbitMQ, so a broker outage does not stop it.
builder.Services.AddPostgres(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddIdentitySignIn(builder.Configuration, builder.Environment);
builder.Services.AddMerchantsModule(builder.Configuration);
builder.Services.AddProvidersModule(builder.Configuration, builder.Environment);
builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddWebhooksModule(builder.Configuration);
builder.Services.RequireWebhookKeys(builder.Configuration);
builder.Services.AddReconciliationModule();
builder.Services.AddBillingModule();
builder.Services.AddAuditModule();

const string byPath = "ByPath";
builder.Services.AddAuthentication(byPath)
    .AddPolicyScheme(byPath, displayName: null, options => options.ForwardDefaultSelector = context =>
        ApiAreas.IsForPeople(context.Request.Path)
            ? SessionAuthenticationHandler.SchemeName
            : ApiKeyAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(
        SessionAuthenticationHandler.SchemeName, configureOptions: null)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName, configureOptions: null);
builder.Services.AddAuthorization();
builder.Services.AddApiRateLimiting(builder.Configuration);

// Endpoints require authentication unless they opt out.
builder.Services.AddFastEndpoints(options =>
{
    options.DisableAutoDiscovery = true;
    options.Assemblies =
    [
        typeof(IdentityModule).Assembly,
        typeof(MerchantsModule).Assembly,
        typeof(ProvidersModule).Assembly,
        typeof(PaymentsModule).Assembly,
        typeof(WebhooksModule).Assembly,
        typeof(ReconciliationModule).Assembly,
        typeof(BillingModule).Assembly,
        typeof(AuditModule).Assembly,
    ];
});
builder.Services.OpenApiDocument(options =>
{
    options.DocumentName = "v1";
    options.Title = "AlvorPay API";
    options.Version = "v1";
    options.EnableJWTBearerAuth = false;
    options.ShortSchemaNames = true;
    options.ExcludeNonFastEndpoints = true;
    options.AutoTagPathSegmentIndex = 3;
    options.AddAuth(ApiKeyAuthenticationHandler.SchemeName, new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Your API key, sent as `Authorization: Bearer {key}`.",
    });
});

WebApplication app = builder.Build();
app.UseHttpSecurity();
app.UseApiProblemDetails();
app.UseAuthentication();
app.UseMiddleware<AccessMiddleware>();
app.UseRateLimiter();
app.UseAuthorization();

app.UseMiddleware<EmptyBodyMiddleware>();
app.UseFastEndpoints(options =>
{
    options.Endpoints.RoutePrefix = "api/v1";
    options.Errors.ResponseBuilder = ValidationProblems.Create;
    options.Errors.ProducesMetadataType = null;

    // "15000" and 150.5 are not amounts. Refusing them is safer than guessing what the client meant.
    options.Serializer.Options.NumberHandling = JsonNumberHandling.Strict;
});
app.MapHealthEndpoints();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().DisableRateLimiting();
}

await app.RunAsync();
