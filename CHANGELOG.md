# Changelog

All notable changes to Czernova ERP are documented in this file.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Releases: https://github.com/Czerny-Systems/czernova-erp/releases
Packages: https://github.com/orgs/Czerny-Systems/packages
Built by [Czerny Systems](https://www.czernysystems.com).

## [1.0.0] - 2026-12-31

First public release of Czernova ERP, a manufacturing ERP by Czerny Systems: a React + Vite + TypeScript desktop console in a black liquid glass theme, backed by a C# ASP.NET Core (.NET 8) API with 122 routes under `/api/v1`.

### Added

- 18 modules in one console: Dashboard and KPIs; Inventory; Bills of Material; Material Requirements Planning; Production and Work Orders; Shop Floor and OEE; Quality (inspections, NCR/CAPA, SPC); Purchasing and Suppliers; Sales; Warehouse; Finance; Human Resources; Maintenance; Engineering Change; CRM; Reports; Administration, RBAC, and Audit; Integrations, Import, and Export.
- 42 routed frontend views with a grouped module sidebar, command palette, keyboard shortcuts, dense data tables, forms, modals, toasts, and hand-built charts (bar, line, donut, sparkline, Gantt, SPC).
- ASP.NET Core API: 122 routes under `/api/v1`, domain validation, problem-details errors, pagination, filtering, search, idempotency handling, health endpoint, and Swagger/OpenAPI via Swashbuckle.
- Shared TypeScript contracts in `packages/shared` (entities, enums, API envelopes, route table), now published as the npm package `@czerny-systems/czernova-shared@1.0.0` to GitHub Packages.
- NuGet package metadata on the API project: `CzernySystems.CzernovaErp.Api` version 1.0.0, for publication to GitHub Packages.
- Seeded demo company (Apex Fabrication Works, Derry Plant and Nashua Plant) with deterministic sample data, clearly labelled in the UI with a demo-data badge, plus an honest "Demo data (API offline)" fallback when the API cannot be reached.
- 19 desktop module screenshots and a desktop demo walkthrough under `docs/screenshots/` and `docs/demo/`, reproducible with `node scripts/capture-screenshots.mjs`.
- Documentation: a 103-item table of contents in the README, module guides under `docs/modules/`, API reference, architecture, data model, design system, security, RBAC, deployment, operations runbook, testing, accessibility, performance, roadmap, and architecture decision records.
- Docker Compose path: web console on http://localhost:8082, API on http://localhost:5080.
- Release automation: `.github/workflows/release.yml` and `.github/workflows/publish-packages.yml` (frontend test/build, `dotnet build`/`test`/`pack`, npm and NuGet publication to GitHub Packages with `GITHUB_TOKEN`). See the activation note in the README, "Releases and Packages".
- This changelog and `RELEASE-v1.0.0.md` release notes.

### Changed

- Version bumped to 1.0.0 across the root package, `apps/web`, `packages/shared`, and the API project.
- The shared package was renamed from the workspace-only `@czernova-erp/shared` to the publishable `@czerny-systems/czernova-shared`, with a compiled `dist` entry point, `exports` map, type declarations, and ESM `.js` import specifiers so the published package loads directly in Node.js 20+.

### Testing

- Frontend: 177 Vitest tests passing and a clean production build (`tsc -b && vite build`) at the 1.0.0 cut.
- Backend: 108 xUnit test methods (117 cases) written. The C# API was authored in an environment without a .NET SDK, so it is complete and inspection-checked but not yet compiled there; the first `dotnet build` and `dotnet test` on a machine with the .NET 8 SDK (or in the release workflow) are the verdict before any production claim.

### Known limitations

- Demo and sample data are labelled; nothing in the demo is a customer record, a measured customer result, or a compliance claim.
- Czernova ERP is not certified for regulated production (for example medical device, aerospace, or pharmaceutical manufacturing under formal quality-system regulation). Operators must validate it against their own quality, traceability, and record-keeping requirements before regulated use.
- Authentication and role enforcement must be completed and verified for any real deployment. Performance figures in the docs are targets until measured.
- The GitHub release and package publication steps that need repository write access beyond the source snapshot (creating the `v1.0.0` tag/release and activating the workflow files) are documented in `RELEASE-v1.0.0.md` and the README.

[1.0.0]: https://github.com/Czerny-Systems/czernova-erp/releases/tag/v1.0.0
