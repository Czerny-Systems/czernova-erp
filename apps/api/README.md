# Czernova ERP — API

Manufacturing ERP backend by Czerny Systems: https://www.czernysystems.com

C# ASP.NET Core minimal APIs on .NET 8, layered as `Endpoints/ Services/
Domain/ Data/ Dtos/ Validation/ Middleware/ Configuration/`. All routes are
versioned under `/api/v1` with RFC 7807 problem-details errors.

> **Demo / simulation.** The seeded company (Apex Fabrication Works, Derry and
> Nashua plants) and every record are fictional and labelled as demo data.
> KPIs are computed from that seed data. This build is **not certified for
> regulated production use**; operator validation is required. Production
> deployment additionally requires real OIDC/JWT authentication (the demo
> `X-Role`/`X-User` headers are a labelled stand-in, not auth) and PostgreSQL
> behind `Data/IErpStore.cs` (connection string via environment / secret
> manager only — never in source or appsettings).

## Run

```bash
cd apps/api
dotnet run --project CzernovaErp.Api   # http://localhost:5080, Swagger at /swagger
dotnet test CzernovaErp.sln            # xUnit service/domain tests
```

Docker (non-root, multi-stage):

```bash
cd apps/api
docker build -f CzernovaErp.Api/Dockerfile -t czernova-erp-api .
docker run --rm -p 5080:5080 czernova-erp-api
```

## Configuration

`appsettings.json` / `appsettings.Production.json` plus environment overrides:
`Product__Name`, `Cors__AllowedOrigins__0`, `RateLimiting__PermitLimit`,
`ConnectionStrings__Postgres` (secret; env/secret manager only).

## Behavior notes

- Backend defines truth: stock adjustments/consumption/shipments cannot drive
  on-hand negative; sales orders are credit-checked; journal entries must
  balance; payments cannot exceed the outstanding invoice amount.
- `Idempotency-Key` header is honored on POST purchase orders, sales orders,
  shipments, and invoices (replays return the original record).
- Every mutation writes an audit-log entry (`GET /api/v1/audit-log`).
- Rate limiting (per IP), config-driven CORS, security headers, structured
  request logging, Swagger/OpenAPI, `/health`, `/health/live`, CSV exports
  (`/api/v1/export/{entity}.csv`, `/api/v1/reports/export/{id}.csv`), global
  search, notifications, and an approval queue are built in.

## Honesty note

This code was authored in an environment without a .NET SDK, so it has not
been compiled or test-run there; it is written to be compile-ready by
inspection. Run `dotnet build` / `dotnet test` on a machine with the .NET 8
SDK and treat that as the verdict.
