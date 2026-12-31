// ============================================================================
// Purpose: Security headers, problem-details exception handling, and the
//          demo RBAC guard (Viewer role is read-only). Production must put
//          real OIDC/JWT authentication in front of this API (zero-trust);
//          the X-Role header here is a labelled demo stand-in, not auth.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

// ===== Core Logic =====
namespace CzernovaErp.Api.Middleware;

/// <summary>Adds conservative security headers to every response.</summary>
public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["Referrer-Policy"] = "no-referrer";
        context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
        context.Response.Headers["X-Product"] = "Czernova ERP";
        await _next(context);
    }
}

/// <summary>Turns unhandled exceptions into RFC 7807 problem details; never leaks stack traces.</summary>
public sealed class ProblemDetailsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProblemDetailsMiddleware> _logger;

    public ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
            if (context.Response.HasStarted) throw;
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            var payload = JsonSerializer.Serialize(new
            {
                type = "about:blank",
                title = "Internal server error",
                status = 500,
                detail = "An unexpected error occurred. The incident was logged.",
                traceId = context.TraceIdentifier,
            });
            await context.Response.WriteAsync(payload);
        }
    }
}

/// <summary>
/// Demo RBAC guard: requests carrying "X-Role: Viewer" may only read.
/// Absent header = demo operator (labelled demo mode). Replace with real
/// authenticated claims before any production use.
/// </summary>
public sealed class DemoRbacMiddleware
{
    private readonly RequestDelegate _next;
    public DemoRbacMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var role = context.Request.Headers["X-Role"].ToString();
        var isMutation = context.Request.Method is "POST" or "PUT" or "PATCH" or "DELETE";
        if (isMutation && string.Equals(role, "Viewer", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                type = "about:blank",
                title = "Forbidden",
                status = 403,
                detail = "The Viewer role is read-only.",
            }));
            return;
        }
        await _next(context);
    }
}
