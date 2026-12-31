// ============================================================================
// Purpose: Single source of truth for product identity and runtime options.
//          All values come from appsettings / environment; no secrets here.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System.Collections.Generic;

// ===== Core Logic =====
namespace CzernovaErp.Api.Configuration;

/// <summary>Product identity, bound from the "Product" config section.</summary>
public sealed class ProductOptions
{
    public string Name { get; set; } = "Czernova ERP";
    public string Company { get; set; } = "Czerny Systems";
    public string Website { get; set; } = "https://www.czernysystems.com";
    public string DemoCompany { get; set; } = "Apex Fabrication Works";
    public bool DemoMode { get; set; } = true;
    public string Currency { get; set; } = "USD";
}

/// <summary>CORS origins, bound from "Cors:AllowedOrigins".</summary>
public sealed class CorsOptions
{
    public List<string> AllowedOrigins { get; set; } = new() { "http://localhost:5173", "http://localhost:8082" };
}

/// <summary>Rate-limit knobs, bound from "RateLimiting".</summary>
public sealed class RateLimitOptions
{
    public int PermitLimit { get; set; } = 600;
    public int WindowSeconds { get; set; } = 60;
}

/// <summary>
/// Persistence knobs. PostgreSQL is the canonical production database.
/// This demo build ships a seeded in-memory store behind repository-style
/// interfaces (Data/IErpStore.cs). In production, supply
/// ConnectionStrings:Postgres via environment / secret manager and swap the
/// store implementation; endpoints and services do not change.
/// </summary>
public sealed class PersistenceOptions
{
    public string Provider { get; set; } = "InMemoryDemo";
    public string PostgresConnectionStringName { get; set; } = "Postgres";
}
