# Czernova ERP v1.0.0

**Czernova ERP** is a manufacturing ERP by [Czerny Systems](https://www.czernysystems.com): inventory, BOM, MRP, production, shop floor, quality, purchasing, sales, warehouse, finance, HR, maintenance, engineering change, CRM, reports, and administration in one dense, keyboard-first desktop console.

- Release date: 2026-12-31
- Tag: `v1.0.0`
- Repository: https://github.com/Czerny-Systems/czernova-erp
- Releases: https://github.com/Czerny-Systems/czernova-erp/releases
- Packages: https://github.com/orgs/Czerny-Systems/packages
- Czerny Systems: https://www.czernysystems.com
- License: MIT

![Czernova ERP dashboard](https://github.com/Czerny-Systems/czernova-erp/blob/main/docs/screenshots/hero.svg)

## What is in this release

A complete manufacturing ERP in two tiers:

- **Frontend:** React + Vite + TypeScript desktop console in a black liquid glass theme. Grouped module sidebar, command palette, keyboard shortcuts, dense data tables, forms, modals, toasts, status pills, and hand-built charts (bar, line, donut, sparkline, Gantt, SPC).
- **Backend:** C# ASP.NET Core (.NET 8) API with 122 routes under `/api/v1`, domain validation, problem-details errors, pagination, filtering, search, idempotency handling, a health endpoint, and Swagger/OpenAPI.
- **Shared contracts:** TypeScript entity shapes, enums, API envelopes, and the route table in `packages/shared`, published as an npm package (below).
- **Demo company:** Apex Fabrication Works (Derry Plant and Nashua Plant) with deterministic, labelled sample data, so every list, filter, workflow, and chart can be exercised immediately. When the API cannot be reached, the console falls back to that seeded demo data and shows an honest "Demo data (API offline)" badge; nothing in offline mode pretends to have saved to a server.

## The 18 modules

| # | Module | What it covers |
|---|---|---|
| 1 | Dashboard and KPIs | One-screen operational picture: orders, stock risk, production, quality, finance, approvals, notifications |
| 2 | Inventory | Item master, stock positions, adjustments, locations, lots, cycle counts, ABC classification, reorder signals |
| 3 | Bills of Material | Multi-level BOMs with revisions, where-used analysis, and cost rollup |
| 4 | Material Requirements Planning | Demand, planned orders, and shortages from sales demand, work orders, stock, lead times, and BOM explosion |
| 5 | Production and Work Orders | Work orders, routings, release control, capacity load, production schedule (Gantt) |
| 6 | Shop Floor and OEE | Operator clock events, material consumption, scrap, downtime reasons, overall equipment effectiveness |
| 7 | Quality | Inspections, nonconformance reports (NCRs), corrective and preventive actions (CAPAs), SPC, certificates |
| 8 | Purchasing and Suppliers | Suppliers, scorecards, requests for quotation, purchase orders, receiving |
| 9 | Sales | Customers, quotes, sales orders, available-to-promise checks, shipments |
| 10 | Warehouse | Pick lists, picking, packing, carriers, sales-order-to-shipment handoff |
| 11 | Finance | Chart of accounts, journal entries, accounts payable and receivable, invoices, payments, variance reporting |
| 12 | Human Resources | Employees, departments, shifts, attendance, skills matrix |
| 13 | Maintenance | Assets, preventive maintenance schedules, maintenance requests, spare parts |
| 14 | Engineering Change | Engineering change requests and orders (ECR/ECO) plus controlled documents |
| 15 | CRM | Leads, opportunities, and activities ahead of quotes and sales orders |
| 16 | Reports | Report catalogue, parameterised runs, CSV export |
| 17 | Administration, RBAC, and Audit | Users, roles, audit log, settings, plants, search, notifications, approvals |
| 18 | Integrations, Import, and Export | Webhooks, entity import, CSV export, reference data (units of measure, currencies, tax codes) |

## Scale, measured

Counted by `scripts/measure.py` in the repository (generated output, dependencies, and binary assets excluded; nothing estimated or rounded up):

- 122 API routes under `/api/v1`
- 42 routed frontend views across the 18 modules
- 177 frontend tests passing (15 Vitest files) and a clean production build at the 1.0.0 cut
- 108 backend xUnit test methods (117 cases) written, awaiting their first `dotnet test` run (see Honest limits)
- 19 desktop module screenshots (1680×1050) plus a desktop demo walkthrough
- A 103-item table of contents in the README, module guides, API reference, architecture and data-model docs, design system, security and RBAC docs, deployment and operations runbooks, and architecture decision records

## Screenshots and demo

- Hero dashboard: https://github.com/Czerny-Systems/czernova-erp/blob/main/docs/screenshots/hero.svg
- Desktop demo walkthrough: https://github.com/Czerny-Systems/czernova-erp/blob/main/docs/demo/demo.svg
- All 19 module screenshots: https://github.com/Czerny-Systems/czernova-erp/tree/main/docs/screenshots
- Screenshot index in the README: https://github.com/Czerny-Systems/czernova-erp#11-screenshot-index

The screenshots are real headless captures of the built app running the seeded demo company, reproducible with `node scripts/capture-screenshots.mjs`. The demo-data badge in the top bar is part of the product, not a watermark.

## Run it

Prerequisites: Node.js 20+ and npm for the frontend; .NET 8 SDK for the API; Docker with Compose for the container path. Commands work in Git Bash on Windows and in macOS and Linux shells.

```bash
git clone https://github.com/Czerny-Systems/czernova-erp.git
cd czernova-erp
npm install
npm --prefix apps/web install

# Frontend (labelled demo mode until the API answers)
npm run dev:web
# open http://localhost:5173

# API (separate terminal)
dotnet run --project apps/api/CzernovaErp.Api
curl http://localhost:5080/api/v1/health
```

Or with Docker Compose (web on http://localhost:8082, API on http://localhost:5080):

```bash
docker compose up --build
docker compose down
```

Tests and builds:

```bash
npm run test:web        # 177 frontend tests
npm run build:web       # tsc -b && vite build
dotnet build apps/api/CzernovaErp.sln
dotnet test apps/api/CzernovaErp.sln
```

First walkthrough: start on the dashboard and note the demo badge, open Inventory and sort by available stock, run MRP and read the shortages, open a released work order, check the shop-floor OEE view, then read the finance AP/AR aging. That loop touches every layer of the system.

## Packages

Both packages are published to GitHub Packages: https://github.com/orgs/Czerny-Systems/packages

### npm: `@czerny-systems/czernova-shared@1.0.0`

Shared TypeScript contracts (entities, enums, API envelopes, `/api/v1` routes), compiled ESM with type declarations, no runtime dependencies, Node.js 20+.

GitHub Packages requires authentication even for public packages. Configure the scope in `.npmrc` with a token that has `read:packages` (never commit the token):

```ini
@czerny-systems:registry=https://npm.pkg.github.com
//npm.pkg.github.com/:_authToken=${GITHUB_TOKEN}
```

```bash
npm install @czerny-systems/czernova-shared@1.0.0
```

```ts
import { API_ROUTES, UOMS } from "@czerny-systems/czernova-shared";
import type { Item, WorkOrder } from "@czerny-systems/czernova-shared";
```

Pack it locally from a clone: `cd packages/shared && npm install && npm run build && npm pack`.

### NuGet: `CzernySystems.CzernovaErp.Api` 1.0.0

The ASP.NET Core (.NET 8) API project, with full NuGet metadata (MIT license expression, authors, description, tags, repository URL).

```bash
dotnet nuget add source https://nuget.pkg.github.com/Czerny-Systems/index.json --name github-czerny-systems --username YOUR_GITHUB_USERNAME --password YOUR_GITHUB_TOKEN --store-password-in-clear-text
dotnet add package CzernySystems.CzernovaErp.Api --version 1.0.0
```

Pack it locally from a clone (requires the .NET 8 SDK):

```bash
dotnet pack apps/api/CzernovaErp.Api/CzernovaErp.Api.csproj --configuration Release --output release-artifacts
# produces release-artifacts/CzernySystems.CzernovaErp.Api.1.0.0.nupkg
```

## Release automation

`.github/workflows/release.yml` verifies the frontend (test and build), builds, tests, and packs the API, packs the npm package, and attaches both artifacts to the GitHub release. `.github/workflows/publish-packages.yml` publishes the npm and NuGet packages to GitHub Packages using `GITHUB_TOKEN` with `packages: write` permission. Both run on a `v*` tag or a published release, and publication is gated on green tests and builds.

Activation status, honestly: the snapshot tooling used to publish this source tree cannot write `.github/workflows/*` (its GitHub App does not hold the workflows permission), so the workflow files may need one manual commit by a maintainer with workflow permission before they run on GitHub. Until that is verified on GitHub, the release and packages are published manually as described below, and no automation is claimed to be running.

## Honest limits

- **Demo data is sample data, labelled.** Apex Fabrication Works, its plants, people, suppliers, customers, and every figure derived from them do not exist; KPIs are computed from the seed data, never invented, and no customer result is claimed anywhere in this release.
- **The C# API is not yet compiled in the authoring environment.** It was written where no .NET SDK was available, so it is complete and inspection-checked but uncompiled there. The first `dotnet build` and `dotnet test` on a machine with the .NET 8 SDK (or in the release workflow) are the verdict before any production claim. The frontend, by contrast, is built and tested: 177/177 tests passing, production build clean.
- **Not certified for regulated production.** Czernova ERP is not certified for medical device, aerospace, pharmaceutical, or other formally regulated manufacturing. Operators must validate it against their own quality, traceability, and record-keeping requirements before regulated use. Nothing in this release is a compliance claim.
- **Authentication and RBAC must be completed and verified** for any real deployment; performance figures in the docs are targets until measured; the demo fallback is a demonstration aid, not an offline-first sync engine.

## Publishing this release (maintainer checklist)

1. Open https://github.com/Czerny-Systems/czernova-erp/releases/new
2. Choose tag `v1.0.0` (create it on publish, targeting `main`).
3. Release title, exactly: `Czernova ERP v1.0.0`
4. Paste this file as the release description.
5. Attach the packed artifacts if available: `czerny-systems-czernova-shared-1.0.0.tgz` and `CzernySystems.CzernovaErp.Api.1.0.0.nupkg`.
6. Publish. If the workflow files are active on GitHub, publishing also triggers package publication to GitHub Packages; otherwise publish manually:

```bash
# npm (token with write:packages)
cd packages/shared && npm install && npm run build && npm publish

# NuGet (token with write:packages)
dotnet pack apps/api/CzernovaErp.Api/CzernovaErp.Api.csproj --configuration Release --output release-artifacts
dotnet nuget push "release-artifacts/*.nupkg" --source "https://nuget.pkg.github.com/Czerny-Systems/index.json" --api-key YOUR_GITHUB_TOKEN --skip-duplicate
```

7. Verify the release at https://github.com/Czerny-Systems/czernova-erp/releases and the packages at https://github.com/orgs/Czerny-Systems/packages

## Changelog

See [CHANGELOG.md](https://github.com/Czerny-Systems/czernova-erp/blob/main/CHANGELOG.md) for the full 1.0.0 entry.

---

Built by [Czerny Systems](https://www.czernysystems.com), a software studio in Derry, New Hampshire building custom web and mobile applications, cloud architecture, API and system integration, and workflow automation. Canonical link: https://www.czernysystems.com
