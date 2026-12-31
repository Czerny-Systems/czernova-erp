// ============================================================================
// Purpose: Shared endpoint plumbing: actor/audit, idempotency replay,
//          paging, and CSV rendering. Keeps module endpoints declarative.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using System.Text;
using CzernovaErp.Api.Data;
using CzernovaErp.Api.Services;
using Microsoft.AspNetCore.Http;

// ===== Core Logic =====
namespace CzernovaErp.Api.Endpoints;

public static class EndpointHelpers
{
    /// <summary>Demo actor identity from header; production uses authenticated claims.</summary>
    public static string Actor(HttpContext context)
    {
        var actor = context.Request.Headers["X-User"].ToString();
        return string.IsNullOrWhiteSpace(actor) ? "demo-operator" : actor;
    }

    public static string Role(HttpContext context)
    {
        var role = context.Request.Headers["X-Role"].ToString();
        return string.IsNullOrWhiteSpace(role) ? "Manager" : role;
    }

    public static void Audit(IErpStore store, HttpContext context, string action, string entity, string id, string details = "")
        => store.AddAudit(Actor(context), action, entity, id, details);

    /// <summary>
    /// If the request carries an Idempotency-Key already seen for this scope,
    /// return the originally created entity instead of creating a duplicate.
    /// </summary>
    public static IResult? IdempotentReplay<T>(
        IErpStore store, HttpContext context, string scope, Func<string, T?> findById) where T : class
    {
        var key = context.Request.Headers["Idempotency-Key"].ToString();
        if (!IdempotencyService.IsValidKey(key)) return null;
        lock (store.Sync)
        {
            if (store.IdempotencyKeys.TryGetValue(scope + ":" + key, out var existingId))
            {
                var existing = findById(existingId);
                if (existing is not null) return Results.Ok(existing);
            }
        }
        return null;
    }

    public static void RememberIdempotency(IErpStore store, HttpContext context, string scope, string entityId)
    {
        var key = context.Request.Headers["Idempotency-Key"].ToString();
        if (!IdempotencyService.IsValidKey(key)) return;
        lock (store.Sync)
        {
            store.IdempotencyKeys[scope + ":" + key] = entityId;
        }
    }

    /// <summary>Optional ?skip=&take= paging; defaults return the full demo list.</summary>
    public static List<T> Page<T>(IEnumerable<T> source, HttpContext context)
    {
        var query = context.Request.Query;
        var skip = int.TryParse(query["skip"], out var parsedSkip) ? Math.Max(0, parsedSkip) : 0;
        var take = int.TryParse(query["take"], out var parsedTake) ? Math.Clamp(parsedTake, 1, 1000) : 1000;
        return source.Skip(skip).Take(take).ToList();
    }

    public static string CsvEscape(object? value)
    {
        var text = value?.ToString() ?? "";
        return text.Contains(',') || text.Contains('"') || text.Contains('\n')
            ? "\"" + text.Replace("\"", "\"\"") + "\""
            : text;
    }

    public static IResult Csv(string fileName, IEnumerable<string> header, IEnumerable<IEnumerable<object?>> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(",", header.Select(CsvEscape)));
        foreach (var row in rows)
            builder.AppendLine(string.Join(",", row.Select(CsvEscape)));
        return Results.Text(builder.ToString(), "text/csv");
    }

    public static string Today() => DateTime.UtcNow.ToString("yyyy-MM-dd");
}
