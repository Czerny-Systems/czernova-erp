// ============================================================================
// Purpose: Backend validation helpers. The server is the authority: clients
//          may pre-validate for UX, but every rule is re-checked here and
//          failures return RFC 7807 problem-details responses.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

// ===== Core Logic =====
namespace CzernovaErp.Api.Validation;

/// <summary>Collects validation errors, then renders them as problem details.</summary>
public sealed class Validator
{
    private readonly List<string> _errors = new();

    public bool IsValid => _errors.Count == 0;
    public IReadOnlyList<string> Errors => _errors;

    public Validator Required(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) _errors.Add($"{field} is required.");
        return this;
    }

    public Validator Positive(decimal value, string field)
    {
        if (value <= 0) _errors.Add($"{field} must be greater than zero.");
        return this;
    }

    public Validator NonNegative(decimal value, string field)
    {
        if (value < 0) _errors.Add($"{field} must not be negative.");
        return this;
    }

    public Validator Range(decimal value, decimal min, decimal max, string field)
    {
        if (value < min || value > max) _errors.Add($"{field} must be between {min} and {max}.");
        return this;
    }

    public Validator Email(string? value, string field)
    {
        if (!string.IsNullOrWhiteSpace(value) && !value.Contains('@'))
            _errors.Add($"{field} must be a valid email address.");
        return this;
    }

    public Validator OneOf(string? value, string field, params string[] allowed)
    {
        if (value is not null && Array.IndexOf(allowed, value) < 0)
            _errors.Add($"{field} must be one of: {string.Join(", ", allowed)}.");
        return this;
    }

    public Validator Check(bool condition, string message)
    {
        if (!condition) _errors.Add(message);
        return this;
    }

    /// <summary>Problem-details result, or null when validation passed.</summary>
    public IResult? ToProblem()
        => IsValid ? null : Results.Problem(
            title: "Validation failed",
            detail: string.Join(" ", _errors),
            statusCode: StatusCodes.Status400BadRequest);
}

/// <summary>Shared problem-details factories so error shapes stay consistent.</summary>
public static class Problems
{
    public static IResult NotFound(string entity, string id)
        => Results.Problem(title: "Not found", detail: $"{entity} '{id}' was not found.", statusCode: 404);

    public static IResult Conflict(string detail)
        => Results.Problem(title: "Conflict", detail: detail, statusCode: 409);

    public static IResult Unprocessable(string detail)
        => Results.Problem(title: "Unprocessable entity", detail: detail, statusCode: 422);

    public static IResult Forbidden(string detail)
        => Results.Problem(title: "Forbidden", detail: detail, statusCode: 403);
}
