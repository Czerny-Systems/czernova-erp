# Testing - Czernova ERP

## Layers

| Layer | Covers | Command |
|---|---|---|
| API unit tests (xUnit) | Domain rules, services, validation | `dotnet test apps/api/CzernovaErp.sln` |
| API integration tests | Endpoints, problem details, idempotency | same suite |
| Frontend tests | Shared components, critical flows, demo fallback | `npm run test:web` |
| Type and build checks | TypeScript, Vite build | `npm run build:web` |
| Manual QA | Click paths, keyboard flows, error states | checklist below |

<!-- C# COMPILE STATUS: coordinator to confirm. Placeholder: API tests require a .NET SDK; record the first green `dotnet build` / `dotnet test` run here with date and SDK version. -->

## Manual QA checklist

- [ ] Dashboard KPIs trace to source records
- [ ] Stop the API: demo badge appears, no fake success
- [ ] Create, edit, and filter in the changed module, keyboard only for one flow
- [ ] Invalid input shows field errors from the server
- [ ] Status transitions refuse impossible steps with a clear reason
- [ ] Outward links and exports work; CSV opens and totals reconcile
- [ ] Phone-width layout keeps primary actions reachable

A green build is not a tested flow. Record what was verified, on what, and what was not.
