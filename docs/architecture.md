# Architecture - Czernova ERP

Czernova ERP is a two-tier system with shared contracts: a React console (`apps/web`), an ASP.NET Core minimal API (`apps/api`), TypeScript contracts (`packages/shared`), and PostgreSQL as the canonical store in the target topology.

```mermaid
flowchart LR
  User[Operator / Planner / Manager] --> Web[apps/web<br/>React 18 + Vite + TypeScript]
  Web -->|HTTPS JSON /api/v1| Api[apps/api<br/>ASP.NET Core minimal APIs]
  Web -.->|API unreachable: labelled demo fallback| Demo[Seeded demo data in client]
  Api --> Svc[Services: business rules]
  Svc --> Dom[Domain: entities and invariants]
  Svc --> Data[Data layer]
  Data --> DB[(PostgreSQL - canonical store, target)]
  Api --> Hooks[Webhooks]
  Api --> Files[CSV import / export]
  Shared[packages/shared<br/>TypeScript contracts] -.-> Web
  Shared -. mirrors DTOs .-> Api
```

## Layers

| Layer | Owns | Never does |
|---|---|---|
| Endpoints | Routing, parsing, status codes | Business rules |
| Services | Transactions, rules, totals | HTTP concerns |
| Domain | Entities, invariants, status transitions | Persistence details |
| Data | Queries, seed, migrations | Rule decisions |
| Dtos | Wire shapes | Behaviour |
| Validation | Input shape and ranges | Cross-record rules (services) |
| Middleware | Errors, idempotency, audit, correlation ids | Module logic |
| Configuration | Options, product name, demo flags | Secrets in source |

## Request lifecycle

1. Console calls `/api/v1/...` with JSON; creation of orders, POs, shipments, and invoices carries an `Idempotency-Key`.
2. Middleware assigns a correlation id and checks idempotency where applicable.
3. Validation rejects malformed input with field-level problem details.
4. The service applies rules inside a transaction and writes audit entries.
5. The response DTO is the only shape returned; errors are RFC 9457 problem details.

## Degraded behaviour

API unreachable: the console serves labelled demo data with a persistent badge. Single-module failure: that panel errors with retry, the rest keeps working. Nothing degraded is silent.

## Decisions

See [adr/](adr/) for the twelve recorded decisions, including backend-defines-truth, problem details, idempotency, and demo fallback.
