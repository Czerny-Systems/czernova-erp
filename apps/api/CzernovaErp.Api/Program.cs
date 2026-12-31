// ============================================================================
// Purpose: Composition root for the Czernova ERP API (.NET 8 minimal APIs).
//          Versioned /api/v1 routes, problem-details errors, rate limiting,
//          config-driven CORS, security headers, structured logging, Swagger.
//          Demo mode serves seeded demo data (Apex Fabrication Works);
//          production requires real OIDC/JWT auth and PostgreSQL (see
//          Configuration/ProductOptions.cs). No secrets in source/config.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using CzernovaErp.Api.Configuration;
using CzernovaErp.Api.Data;
using CzernovaErp.Api.Endpoints;
using CzernovaErp.Api.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;

// ===== Core Logic =====
var builder = WebApplication.CreateBuilder(args);

// Configuration (appsettings + environment overrides; secrets via env/secret manager only).
builder.Services.Configure<ProductOptions>(builder.Configuration.GetSection("Product"));
builder.Services.Configure<CorsOptions>(builder.Configuration.GetSection("Cors"));
builder.Services.Configure<RateLimitOptions>(builder.Configuration.GetSection("RateLimiting"));
builder.Services.Configure<PersistenceOptions>(builder.Configuration.GetSection("Persistence"));

var product = builder.Configuration.GetSection("Product").Get<ProductOptions>() ?? new ProductOptions();
var cors = builder.Configuration.GetSection("Cors").Get<CorsOptions>() ?? new CorsOptions();
var rateLimit = builder.Configuration.GetSection("RateLimiting").Get<RateLimitOptions>() ?? new RateLimitOptions();

// Seeded in-memory demo store behind the repository interface (PostgreSQL-ready).
builder.Services.AddSingleton<IErpStore, InMemoryErpStore>();

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = $"{product.Name} API",
        Version = "v1",
        Description = $"Manufacturing ERP API by {product.Company}. Demo data for the sample company " +
                      $"({product.DemoCompany}) and labelled. Not certified for regulated production use.",
        Contact = new OpenApiContact { Name = product.Company, Url = new Uri(product.Website) },
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy => policy
        .WithOrigins(cors.AllowedOrigins.ToArray())
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimit.PermitLimit,
                Window = TimeSpan.FromSeconds(rateLimit.WindowSeconds),
                QueueLimit = 0,
            }));
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

// Structured request logging (method/path/status/duration; no payloads, no secrets).
app.Use(async (context, next) =>
{
    var started = DateTime.UtcNow;
    await next();
    app.Logger.LogInformation("{Method} {Path} -> {Status} in {ElapsedMs}ms",
        context.Request.Method, context.Request.Path, context.Response.StatusCode,
        (DateTime.UtcNow - started).TotalMilliseconds);
});

app.UseMiddleware<ProblemDetailsMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<DemoRbacMiddleware>();
app.UseCors("WebClient");
app.UseRateLimiter();

if (app.Environment.IsDevelopment() || product.DemoMode)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", $"{product.Name} API v1");
        options.DocumentTitle = $"{product.Name} API";
    });
}

// Root + unversioned health for load balancers; versioned health lives in MapDashboard.
app.MapGet("/", () => Results.Ok(new
{
    Product = product.Name,
    Company = product.Company,
    Website = product.Website,
    DemoMode = product.DemoMode,
    Api = "/api/v1",
    Swagger = "/swagger",
}));
app.MapHealthChecks("/health/live");
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

var api = app.MapGroup("/api/v1");
api.MapDashboard();
api.MapInventory();
api.MapBoms();
api.MapMrp();
api.MapProduction();
api.MapShopfloor();
api.MapQuality();
api.MapPurchasing();
api.MapSales();
api.MapWarehouse();
api.MapFinance();
api.MapHr();
api.MapMaintenance();
api.MapEngineering();
api.MapCrm();
api.MapReports();
api.MapAdmin();
api.MapIntegrations();
api.MapPlatform();

app.Run();

// Exposed for potential WebApplicationFactory integration tests.
public partial class Program { }
