# Czernova ERP

**Czernova ERP** is a manufacturing ERP by [Czerny Systems](https://www.czernysystems.com): inventory, BOM, MRP, production, shop floor, quality, purchasing, sales, warehouse, finance, HR, maintenance, engineering change, CRM, reports, and administration in one dense, keyboard-first console.

![Czernova ERP dashboard](docs/screenshots/hero.svg)

> **Demo honesty:** the demo company (Apex Fabrication Works), its plants, people, suppliers, customers, and every figure derived from them are sample and labelled in the UI. Czernova ERP is not certified for regulated production; operator validation is required before any regulated use. See [Honesty and Scope](#97-demo-and-simulation-labelling).

**Measured scale (2026-12-31, counted by `scripts/measure.py`):** 285 source/docs files · 20,592 lines (C# 5,062 · TypeScript/TSX 7,357 · Markdown 3,750 · CSS 611 · Python 761) · 122 API routes under `/api/v1` · 42 routed frontend views · 177 frontend tests passing · 108 backend xUnit test methods (117 cases) written, awaiting first `dotnet test` run · 19 desktop module screenshots · 103-item table of contents below.

## Table of contents

### Overview

1. [What this system is](#1-what-this-system-is)
2. [Who it is for](#2-who-it-is-for)
3. [What it is not](#3-what-it-is-not)
4. [Core principles](#4-core-principles)
5. [Product name status](#5-product-name-status)
6. [Repository map](#6-repository-map)

### Demo and Screenshots

7. [Hero screenshot](#7-hero-screenshot)
8. [Desktop demo walkthrough](#8-desktop-demo-walkthrough)
9. [Demo company and seed data](#9-demo-company-and-seed-data)
10. [Demo data badge and API offline mode](#10-demo-data-badge-and-api-offline-mode)
11. [Screenshot index](#11-screenshot-index)

### Modules

12. [Dashboard and KPIs](#12-dashboard-and-kpis)
13. [Inventory and items](#13-inventory-and-items)
14. [Item detail and stock positions](#14-item-detail-and-stock-positions)
15. [Locations, lots, and cycle counts](#15-locations-lots-and-cycle-counts)
16. [Bills of material](#16-bills-of-material)
17. [Material requirements planning](#17-material-requirements-planning)
18. [Production and work orders](#18-production-and-work-orders)
19. [Schedule and capacity](#19-schedule-and-capacity)
20. [Shop floor, downtime, and OEE](#20-shop-floor-downtime-and-oee)
21. [Quality, inspections, and SPC](#21-quality-inspections-and-spc)
22. [Nonconformance and CAPA](#22-nonconformance-and-capa)
23. [Suppliers and purchasing](#23-suppliers-and-purchasing)
24. [Customers, quotes, and sales orders](#24-customers-quotes-and-sales-orders)
25. [Warehouse, picking, packing, and shipments](#25-warehouse-picking-packing-and-shipments)
26. [Finance and general ledger](#26-finance-and-general-ledger)
27. [Accounts payable, receivable, and invoices](#27-accounts-payable-receivable-and-invoices)
28. [Human resources and skills](#28-human-resources-and-skills)
29. [Maintenance and assets](#29-maintenance-and-assets)
30. [Engineering change and documents](#30-engineering-change-and-documents)
31. [CRM: leads, opportunities, and activities](#31-crm-leads-opportunities-and-activities)
32. [Reports and exports](#32-reports-and-exports)
33. [Administration, RBAC, audit, and settings](#33-administration-rbac-audit-and-settings)

### Architecture

34. [System context](#34-system-context)
35. [Container architecture](#35-container-architecture)
36. [Request lifecycle](#36-request-lifecycle)
37. [Layering rules](#37-layering-rules)
38. [Offline and degraded behaviour](#38-offline-and-degraded-behaviour)
39. [Integration points](#39-integration-points)
40. [Architecture decisions](#40-architecture-decisions)

### Frontend

41. [React application structure](#41-react-application-structure)
42. [Routing and views](#42-routing-and-views)
43. [Shared components](#43-shared-components)
44. [Command palette and keyboard shortcuts](#44-command-palette-and-keyboard-shortcuts)
45. [State, data fetching, and demo fallback](#45-state-data-fetching-and-demo-fallback)
46. [Responsive behaviour](#46-responsive-behaviour)

### Backend

47. [ASP.NET Core structure](#47-aspnet-core-structure)
48. [Endpoints and services](#48-endpoints-and-services)
49. [Domain and validation](#49-domain-and-validation)
50. [Middleware and error handling](#50-middleware-and-error-handling)
51. [Configuration and product options](#51-configuration-and-product-options)
52. [Background and scheduled work](#52-background-and-scheduled-work)

### Data

53. [Data model overview](#53-data-model-overview)
54. [Entity relationships](#54-entity-relationships)
55. [Seed data design](#55-seed-data-design)
56. [Identifiers, statuses, and audit fields](#56-identifiers-statuses-and-audit-fields)
57. [Import, export, and data ownership](#57-import-export-and-data-ownership)

### API

58. [API conventions](#58-api-conventions)
59. [Authentication and authorization model](#59-authentication-and-authorization-model)
60. [Idempotency](#60-idempotency)
61. [Problem details errors](#61-problem-details-errors)
62. [Pagination, filtering, and search](#62-pagination-filtering-and-search)
63. [API summary table](#63-api-summary-table)

### Design

64. [Black liquid glass design system](#64-black-liquid-glass-design-system)
65. [Typography and density](#65-typography-and-density)
66. [Status language and colour](#66-status-language-and-colour)
67. [Forms, tables, and charts](#67-forms-tables-and-charts)

### Getting Started

68. [Prerequisites](#68-prerequisites)
69. [Clone and install](#69-clone-and-install)
70. [Run the frontend](#70-run-the-frontend)
71. [Run the API](#71-run-the-api)
72. [Run with Docker Compose](#72-run-with-docker-compose)
73. [First walkthrough](#73-first-walkthrough)

### Configuration

74. [Environment variables](#74-environment-variables)
75. [Frontend configuration](#75-frontend-configuration)
76. [Backend configuration](#76-backend-configuration)
77. [Ports and URLs](#77-ports-and-urls)

### Testing

78. [Test strategy](#78-test-strategy)
79. [Frontend tests](#79-frontend-tests)
80. [Backend tests](#80-backend-tests)
81. [Manual QA checklist](#81-manual-qa-checklist)

### Deployment

82. [Deployment topology](#82-deployment-topology)
83. [Docker images](#83-docker-images)
84. [Reverse proxy and TLS](#84-reverse-proxy-and-tls)
85. [Release checklist](#85-release-checklist)

### Releases and Packages

- [Releases and Packages](#releases-and-packages) (unnumbered; the numbered table of contents stays at 103 items)

### Security

86. [Security model](#86-security-model)
87. [Secrets and configuration hygiene](#87-secrets-and-configuration-hygiene)
88. [Input validation and output encoding](#88-input-validation-and-output-encoding)
89. [Audit, approvals, and least privilege](#89-audit-approvals-and-least-privilege)

### Accessibility

90. [Accessibility commitments](#90-accessibility-commitments)
91. [Keyboard and focus management](#91-keyboard-and-focus-management)

### Performance

92. [Performance targets](#92-performance-targets)
93. [Performance practices](#93-performance-practices)

### Operations

94. [Health checks and observability](#94-health-checks-and-observability)
95. [Backup, restore, and recovery](#95-backup-restore-and-recovery)
96. [Operations runbook summary](#96-operations-runbook-summary)

### Honesty and Scope

97. [Demo and simulation labelling](#97-demo-and-simulation-labelling)
98. [Certification and regulated production](#98-certification-and-regulated-production)
99. [Known limitations and compile status](#99-known-limitations-and-compile-status)

### Roadmap

100. [Roadmap](#100-roadmap)

### Contributing

101. [Contributing](#101-contributing)

### License and About

102. [License](#102-license)
103. [About Czerny Systems](#103-about-czerny-systems)

---

## Overview

### 1. What this system is

Czernova ERP is a manufacturing enterprise resource planning (ERP) system by [Czerny Systems](https://www.czernysystems.com). It brings the daily operating picture of a discrete manufacturer into one console: what you stock, what you build, what you buy, what you sell, what it costs, and where quality or capacity is at risk.

The system covers inventory, bills of material, material requirements planning, production and shop-floor execution, quality, purchasing, sales, warehouse, finance, human resources, maintenance, engineering change, CRM, reporting, administration, and integrations. Modules share one item master, one status language, and one audit trail, so a number seen on the dashboard can be traced to the record that produced it.

Czernova ERP is original software. Its interface, data model, demo company, and documentation were written for this project; it is not a clone of any incumbent ERP and uses no third-party ERP trademarks, screens, or copy.

### 2. Who it is for

- **Operations managers** who need stock risk, late orders, capacity load, and quality holds in one view instead of five spreadsheets.
- **Planners and buyers** running MRP, chasing shortages, raising purchase orders, and receiving against them.
- **Production supervisors and operators** releasing work orders, clocking onto operations, recording consumption, scrap, and downtime.
- **Quality teams** running inspections, NCRs, CAPAs, and statistical process control.
- **Finance teams** who need journal, AP, AR, invoicing, payments, and variance tied to operational documents.
- **Engineers** controlling BOM revisions and engineering change with where-used impact analysis.
- **Evaluators and developers** who want a readable, full-surface ERP codebase: React and TypeScript in front, ASP.NET Core minimal APIs behind, shared contracts between them.

### 3. What it is not

- It is **not certified for regulated production**. See [Certification and regulated production](#98-certification-and-regulated-production).
- It is **not a hosted service**. There is no production tenant, no customer data, and no uptime claim. You run it yourself.
- It is **not a payroll, tax-filing, or banking product**. Finance covers operational accounting records, not statutory filing.
- It is **not a replacement for operator judgement**. MRP planned orders, ATP dates, and reorder signals are recommendations a planner reviews, not automatic commitments.
- Demo figures are **not results**. Every KPI in the demo is computed from seeded demo dataset data for a demo company.

### 4. Core principles

1. **Backend defines truth.** Business rules, totals, and status transitions belong to the API; the frontend renders and collects input, it does not invent outcomes.
2. **Honest states.** If the API is offline the UI says "Demo data (API offline)". A failed save never shows a success toast.
3. **One source of truth per fact.** One item master, one pricing/status vocabulary, shared TypeScript contracts mirroring API DTOs, no parallel copies.
4. **Audit everything that matters.** Stock adjustments, approvals, journal postings, and status changes carry who, when, and why.
5. **Idempotent writes where money or stock moves.** Orders, purchase orders, shipments, and invoices accept an `Idempotency-Key` so a retry cannot double-post.
6. **Dense, keyboard-first console.** Desktop-first ERP work is scanning and comparing; the design favours information density, tables, and shortcuts over marketing whitespace.
7. **No invented numbers.** Performance figures in this documentation are labelled targets until measured; demo data is labelled as demo data.

### 5. Product name status

Czernova ERP is the product name, by Czerny Systems. The repository is `Czerny-Systems/czernova-erp`. The display name lives in one frontend constant (`apps/web/src/config/product.ts`, `PRODUCT_NAME`) and one backend options class (`Configuration/ProductOptions.cs`), so branding stays consistent across the console, API metadata, and documentation. Backend namespaces use the `CzernovaErp.*` prefix.

### 6. Repository map

| Path | What lives there |
|---|---|
| `apps/web` | React 18 + Vite 5 + TypeScript console |
| `apps/api` | ASP.NET Core minimal API solution and xUnit tests |
| `packages/shared` | TypeScript contracts mirroring API DTOs |
| `docs` | Architecture, API reference, data model, module guides, ADRs, runbook |
| `docs/screenshots` | Product screenshots referenced by this README |
| `docs/demo` | Desktop demo walkthrough asset |
| `scripts` | Repository automation and maintenance scripts |
| `.github` | Issue and pull request templates |

The full folder tree is in the [Repository map](#6-repository-map) companion section of the architecture documentation and reproduced under Architecture below.

<!-- TREE:START -->
```text
czernova-erp/
|-- .github/
|   |-- ISSUE_TEMPLATE/
|   |   |-- bug_report.md
|   |   |-- config.yml
|   |   `-- feature_request.md
|   `-- pull_request_template.md
|-- apps/
|   |-- api/
|   |   |-- CzernovaErp.Api/
|   |   |   |-- Configuration/
|   |   |   |   `-- ProductOptions.cs
|   |   |   |-- Data/
|   |   |   |   |-- IErpStore.cs
|   |   |   |   |-- InMemoryErpStore.cs
|   |   |   |   `-- SeedData.cs
|   |   |   |-- Domain/
|   |   |   |   `-- Entities.cs
|   |   |   |-- Dtos/
|   |   |   |   `-- Requests.cs
|   |   |   |-- Endpoints/
|   |   |   |   |-- CommerceEndpoints.cs
|   |   |   |   |-- EndpointHelpers.cs
|   |   |   |   |-- FinanceEndpoints.cs
|   |   |   |   |-- InventoryEndpoints.cs
|   |   |   |   |-- PlatformEndpoints.cs
|   |   |   |   `-- ProductionEndpoints.cs
|   |   |   |-- Middleware/
|   |   |   |   `-- SecurityMiddleware.cs
|   |   |   |-- Services/
|   |   |   |   |-- FinanceServices.cs
|   |   |   |   |-- OperationsServices.cs
|   |   |   |   `-- PlanningServices.cs
|   |   |   |-- Validation/
|   |   |   |   `-- Validator.cs
|   |   |   |-- appsettings.json
|   |   |   |-- appsettings.Production.json
|   |   |   |-- CzernovaErp.Api.csproj
|   |   |   |-- Dockerfile
|   |   |   |-- GlobalUsings.cs
|   |   |   `-- Program.cs
|   |   |-- CzernovaErp.Api.Tests/
|   |   |   |-- CzernovaErp.Api.Tests.csproj
|   |   |   |-- FinanceTests.cs
|   |   |   |-- OperationsTests.cs
|   |   |   |-- PlanningTests.cs
|   |   |   `-- SeedTests.cs
|   |   |-- .dockerignore
|   |   |-- CzernovaErp.sln
|   |   `-- README.md
|   `-- web/
|       |-- src/
|       |   |-- components/
|       |   |   |-- charts/
|       |   |   |   |-- BarChart.tsx
|       |   |   |   |-- chartUtils.test.ts
|       |   |   |   |-- chartUtils.ts
|       |   |   |   |-- DonutChart.tsx
|       |   |   |   |-- GanttChart.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- LineChart.tsx
|       |   |   |   |-- Sparkline.tsx
|       |   |   |   `-- SpcChart.tsx
|       |   |   |-- layout/
|       |   |   |   |-- AppShell.tsx
|       |   |   |   |-- CommandPalette.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- nav.test.ts
|       |   |   |   |-- nav.ts
|       |   |   |   |-- Sidebar.tsx
|       |   |   |   `-- Topbar.tsx
|       |   |   `-- ui/
|       |   |       |-- DataTable.tsx
|       |   |       |-- EmptyState.tsx
|       |   |       |-- EntityView.tsx
|       |   |       |-- FormField.tsx
|       |   |       |-- GlassCard.tsx
|       |   |       |-- index.ts
|       |   |       |-- KpiCard.tsx
|       |   |       |-- Modal.tsx
|       |   |       |-- PageHeader.tsx
|       |   |       |-- SearchInput.tsx
|       |   |       |-- Skeleton.tsx
|       |   |       |-- StatusPill.tsx
|       |   |       |-- Tabs.tsx
|       |   |       |-- Toast.tsx
|       |   |       |-- Toggle.tsx
|       |   |       `-- types.ts
|       |   |-- config/
|       |   |   `-- product.ts
|       |   |-- data/
|       |   |   |-- admin.ts
|       |   |   |-- crm.ts
|       |   |   |-- customers.ts
|       |   |   |-- engineering.ts
|       |   |   |-- finance.ts
|       |   |   |-- helpers.ts
|       |   |   |-- index.ts
|       |   |   |-- inventory.ts
|       |   |   |-- items.ts
|       |   |   |-- maintenance.ts
|       |   |   |-- people.ts
|       |   |   |-- production.ts
|       |   |   |-- purchasing.ts
|       |   |   |-- quality.ts
|       |   |   |-- sales.ts
|       |   |   |-- seed.test.ts
|       |   |   `-- suppliers.ts
|       |   |-- features/
|       |   |   |-- admin/
|       |   |   |   |-- Admin.tsx
|       |   |   |   |-- Audit.tsx
|       |   |   |   `-- index.ts
|       |   |   |-- bom/
|       |   |   |   |-- BomDetail.tsx
|       |   |   |   |-- Boms.tsx
|       |   |   |   `-- index.ts
|       |   |   |-- crm/
|       |   |   |   |-- Crm.tsx
|       |   |   |   `-- index.ts
|       |   |   |-- dashboard/
|       |   |   |   |-- Dashboard.tsx
|       |   |   |   `-- index.ts
|       |   |   |-- engineering/
|       |   |   |   |-- Engineering.tsx
|       |   |   |   `-- index.ts
|       |   |   |-- finance/
|       |   |   |   |-- ApAr.tsx
|       |   |   |   |-- Finance.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- Invoices.tsx
|       |   |   |   `-- Journal.tsx
|       |   |   |-- hr/
|       |   |   |   |-- Attendance.tsx
|       |   |   |   |-- Employees.tsx
|       |   |   |   |-- index.ts
|       |   |   |   `-- Skills.tsx
|       |   |   |-- inventory/
|       |   |   |   |-- CycleCounts.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- Inventory.tsx
|       |   |   |   |-- ItemDetail.tsx
|       |   |   |   |-- Locations.tsx
|       |   |   |   `-- Lots.tsx
|       |   |   |-- maintenance/
|       |   |   |   |-- index.ts
|       |   |   |   `-- Maintenance.tsx
|       |   |   |-- mrp/
|       |   |   |   |-- index.ts
|       |   |   |   `-- Mrp.tsx
|       |   |   |-- production/
|       |   |   |   |-- Capacity.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- Schedule.tsx
|       |   |   |   `-- WorkOrders.tsx
|       |   |   |-- purchasing/
|       |   |   |   |-- index.ts
|       |   |   |   |-- Purchasing.tsx
|       |   |   |   |-- Receiving.tsx
|       |   |   |   `-- Suppliers.tsx
|       |   |   |-- quality/
|       |   |   |   |-- index.ts
|       |   |   |   |-- NcrCapa.tsx
|       |   |   |   |-- Quality.tsx
|       |   |   |   `-- Spc.tsx
|       |   |   |-- reports/
|       |   |   |   |-- index.ts
|       |   |   |   `-- Reports.tsx
|       |   |   |-- sales/
|       |   |   |   |-- Customers.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- Quotes.tsx
|       |   |   |   |-- SalesOrders.tsx
|       |   |   |   `-- Shipments.tsx
|       |   |   |-- shopfloor/
|       |   |   |   |-- index.ts
|       |   |   |   |-- Oee.tsx
|       |   |   |   `-- Shopfloor.tsx
|       |   |   |-- system/
|       |   |   |   |-- Approvals.tsx
|       |   |   |   |-- Help.tsx
|       |   |   |   |-- index.ts
|       |   |   |   |-- Legal.tsx
|       |   |   |   |-- NotFound.tsx
|       |   |   |   |-- Notifications.tsx
|       |   |   |   |-- Onboarding.tsx
|       |   |   |   |-- SearchResults.tsx
|       |   |   |   `-- Settings.tsx
|       |   |   |-- warehouse/
|       |   |   |   |-- index.ts
|       |   |   |   `-- Warehouse.tsx
|       |   |   |-- shared.test.ts
|       |   |   `-- shared.ts
|       |   |-- hooks/
|       |   |   |-- index.ts
|       |   |   |-- useHashRoute.test.ts
|       |   |   |-- useHashRoute.ts
|       |   |   |-- useKeyboardShortcuts.ts
|       |   |   `-- useToastState.ts
|       |   |-- lib/
|       |   |   |-- bom.ts
|       |   |   |-- crm.ts
|       |   |   |-- csv.ts
|       |   |   |-- dashboard.test.ts
|       |   |   |-- dashboard.ts
|       |   |   |-- erp.ts
|       |   |   |-- finance.test.ts
|       |   |   |-- finance.ts
|       |   |   |-- format.test.ts
|       |   |   |-- format.ts
|       |   |   |-- ids.ts
|       |   |   |-- inventory.test.ts
|       |   |   |-- inventory.ts
|       |   |   |-- math.test.ts
|       |   |   |-- math.ts
|       |   |   |-- mrp.test.ts
|       |   |   |-- mrp.ts
|       |   |   |-- production.test.ts
|       |   |   |-- production.ts
|       |   |   |-- purchasing.ts
|       |   |   |-- quality.ts
|       |   |   |-- sales.ts
|       |   |   |-- status.test.ts
|       |   |   |-- status.ts
|       |   |   |-- table.test.ts
|       |   |   |-- table.ts
|       |   |   `-- types.ts
|       |   |-- services/
|       |   |   |-- client.ts
|       |   |   |-- endpoints.test.ts
|       |   |   |-- endpoints.ts
|       |   |   |-- health.ts
|       |   |   `-- index.ts
|       |   |-- store/
|       |   |   |-- context.ts
|       |   |   |-- index.ts
|       |   |   `-- StoreProvider.tsx
|       |   |-- styles/
|       |   |   |-- base.css
|       |   |   |-- charts.css
|       |   |   |-- components.css
|       |   |   |-- feedback.css
|       |   |   |-- index.css
|       |   |   |-- layout.css
|       |   |   `-- tables.css
|       |   |-- App.tsx
|       |   |-- main.tsx
|       |   |-- routes.tsx
|       |   `-- vite-env.d.ts
|       |-- .prettierrc.json
|       |-- Dockerfile
|       |-- index.html
|       |-- nginx.conf
|       |-- package-lock.json
|       |-- package.json
|       |-- tsconfig.json
|       |-- tsconfig.tsbuildinfo
|       `-- vite.config.ts
|-- docs/
|   |-- adr/
|   |   |-- 0001-react-vite-and-typescript-frontend.md
|   |   |-- 0002-aspnet-core-minimal-apis-backend.md
|   |   |-- 0003-backend-defines-truth.md
|   |   |-- 0004-shared-typescript-contracts.md
|   |   |-- 0005-rfc-9457-problem-details.md
|   |   |-- 0006-idempotency-keys-on-money-and-stock-creation.md
|   |   |-- 0007-labelled-demo-fallback.md
|   |   |-- 0008-black-liquid-glass-design-system.md
|   |   |-- 0009-postgresql-as-canonical-store.md
|   |   |-- 0010-deterministic-demo-seed-data.md
|   |   |-- 0011-role-based-access-with-audit.md
|   |   |-- 0012-csv-import-and-export-as-first-class-features.md
|   |   `-- README.md
|   |-- demo/
|   |   |-- .gitkeep
|   |   `-- demo.svg
|   |-- modules/
|   |   |-- admin.md
|   |   |-- bom.md
|   |   |-- crm.md
|   |   |-- dashboard.md
|   |   |-- engineering.md
|   |   |-- finance.md
|   |   |-- hr.md
|   |   |-- integrations.md
|   |   |-- inventory.md
|   |   |-- maintenance.md
|   |   |-- mrp.md
|   |   |-- production.md
|   |   |-- purchasing.md
|   |   |-- quality.md
|   |   |-- README.md
|   |   |-- reports.md
|   |   |-- sales.md
|   |   |-- shop-floor.md
|   |   `-- warehouse.md
|   |-- screenshots/
|   |   |-- .gitkeep
|   |   |-- admin.svg
|   |   |-- bom.svg
|   |   |-- crm.svg
|   |   |-- dashboard.svg
|   |   |-- employees.svg
|   |   |-- engineering.svg
|   |   |-- finance.svg
|   |   |-- hero.svg
|   |   |-- inventory.svg
|   |   |-- maintenance.svg
|   |   |-- manifest.json
|   |   |-- mrp.svg
|   |   |-- oee.svg
|   |   |-- purchasing.svg
|   |   |-- quality.svg
|   |   |-- reports.svg
|   |   |-- sales-orders.svg
|   |   |-- schedule.svg
|   |   |-- shopfloor.svg
|   |   |-- spc.svg
|   |   `-- warehouse.svg
|   |-- accessibility.md
|   |-- api-reference.md
|   |-- architecture.md
|   |-- contributing.md
|   |-- data-model.md
|   |-- deployment.md
|   |-- design-system.md
|   |-- glossary.md
|   |-- import-export.md
|   |-- operations-runbook.md
|   |-- performance.md
|   |-- rbac.md
|   |-- roadmap.md
|   |-- security.md
|   `-- testing.md
|-- packages/
|   `-- shared/
|       |-- src/
|       |   |-- entities/
|       |   |   |-- admin.ts
|       |   |   |-- assets.ts
|       |   |   |-- crm.ts
|       |   |   |-- engineering.ts
|       |   |   |-- finance.ts
|       |   |   |-- index.ts
|       |   |   |-- inventory.ts
|       |   |   |-- manufacturing.ts
|       |   |   |-- people.ts
|       |   |   |-- purchasing.ts
|       |   |   |-- quality.ts
|       |   |   `-- sales.ts
|       |   |-- api.ts
|       |   |-- enums.ts
|       |   |-- index.ts
|       |   |-- primitives.ts
|       |   `-- routes.ts
|       |-- package.json
|       `-- tsconfig.json
|-- scripts/
|   |-- build-demo-assets.py
|   |-- capture-screenshots.mjs
|   |-- measure.py
|   |-- README.md
|   `-- verify-branding.py
|-- .gitignore
|-- docker-compose.yml
|-- LICENSE
|-- package.json
`-- README.md
```
<!-- TREE:END -->

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Demo and Screenshots

### 7. Hero screenshot

![Czernova ERP dashboard](docs/screenshots/hero.svg)

The hero image shows the Czernova ERP dashboard for the demo company, Apex Fabrication Works: KPI cards, trend and mix charts, stock-risk and order summaries, and the grouped module sidebar, all in the black liquid glass theme. The demo-data badge in the top bar is part of the product, not a watermark added for the screenshot.

### 8. Desktop demo walkthrough

![Czernova ERP desktop demo](docs/demo/demo.svg)

The desktop demo asset walks the main operator loop at desktop width: dashboard, inventory risk, MRP shortages, a released work order on the shop floor, quality hold, and the finance picture. It is a demonstration of the seeded demo company, not a recording of a customer system.

### 9. Demo company and seed data

The demo company is **Apex Fabrication Works**, a sample fabricator with two plants, **Derry Plant** and **Nashua Plant**. Seed data is deterministic and sample: roughly 40 items (raw material, work in progress, and finished goods such as brackets, housings, shafts, motors, fasteners, and sheet metal), 12 suppliers, 14 customers, 24 employees, 10 work centers, 18 work orders, 16 purchase orders, 15 sales orders, multi-level BOMs for 6 finished goods, quality records, about 30 general ledger accounts, about 14 maintenance assets, plus leads and opportunities. Statuses are deliberately varied so every list, filter, and pill can be exercised. Currency is USD. Units of measure are EA, LB, FT, GAL, HR, and BOX. Seed dates are fixed in 2026 so screenshots and tests are reproducible.

### 10. Demo data badge and API offline mode

The frontend talks to the API at `VITE_API_BASE` (default `http://localhost:5080`). When the API cannot be reached, the console falls back to seeded demo data and shows an honest **"Demo data (API offline)"** badge in the top bar. Nothing in offline mode pretends to have saved to a server: writes are local to the demo session and the badge stays visible until a live API answers.

### 11. Screenshot index

| Surface | Asset |
|---|---|
| Dashboard hero | `docs/screenshots/hero.svg` |
| Desktop demo walkthrough | `docs/demo/demo.svg` |

All 19 module screenshots below are real headless captures (1680×1050) of the built app running the seeded demo company, reproducible with `node scripts/capture-screenshots.mjs`. Never publish a screenshot containing real customer, employee, or supplier data.

| Module | Screenshot |
|---|---|
| Dashboard | ![dashboard](docs/screenshots/dashboard.svg) |
| Inventory | ![inventory](docs/screenshots/inventory.svg) |
| Bom | ![bom](docs/screenshots/bom.svg) |
| Mrp | ![mrp](docs/screenshots/mrp.svg) |
| Schedule | ![schedule](docs/screenshots/schedule.svg) |
| Shopfloor | ![shopfloor](docs/screenshots/shopfloor.svg) |
| Oee | ![oee](docs/screenshots/oee.svg) |
| Quality | ![quality](docs/screenshots/quality.svg) |
| Spc | ![spc](docs/screenshots/spc.svg) |
| Purchasing | ![purchasing](docs/screenshots/purchasing.svg) |
| Sales Orders | ![sales-orders](docs/screenshots/sales-orders.svg) |
| Warehouse | ![warehouse](docs/screenshots/warehouse.svg) |
| Finance | ![finance](docs/screenshots/finance.svg) |
| Employees | ![employees](docs/screenshots/employees.svg) |
| Maintenance | ![maintenance](docs/screenshots/maintenance.svg) |
| Engineering | ![engineering](docs/screenshots/engineering.svg) |
| Crm | ![crm](docs/screenshots/crm.svg) |
| Reports | ![reports](docs/screenshots/reports.svg) |
| Admin | ![admin](docs/screenshots/admin.svg) |

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Modules

### 12. Dashboard and KPIs

One-screen operational picture computed from seed or live data: orders, stock risk, production, quality, finance, and approvals.

**Primary workflows.** Review KPI cards; inspect trend and mix charts; follow a KPI into its owning module; check notifications and pending approvals.

**Screens.** Dashboard, notifications, approvals.

**Core records.** KPI snapshots derived from orders, items, work orders, inspections, invoices.

**Status language.** Derived; no editable status.

**Guide.** See [docs/modules/dashboard.md](docs/modules/dashboard.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).


### Feature matrix

| Module | Purpose | Screens |
|---|---|---|
| Dashboard and KPIs | One-screen operational picture computed from seed or live data: orders, stock risk, production, quality, finance, and approvals. | Dashboard, notifications, approvals |
| Inventory | Item master, stock positions, adjustments, locations, lots, cycle counts, ABC classification, and reorder signals. | Inventory, item detail, locations, lots, cycle counts |
| Bills of Material | Multi-level bills of material with revisions, where-used analysis, and cost rollup for finished goods and assemblies. | BOM list, BOM detail |
| Material Requirements Planning | Demand, planned orders, and shortages derived from sales demand, work orders, stock, lead times, and BOM explosion. | MRP demand, planned orders, shortages |
| Production and Work Orders | Work orders, routings, release control, capacity load, and the production schedule. | Work orders, schedule (Gantt), capacity |
| Shop Floor and OEE | Operator clock events, material consumption, scrap, downtime reasons, and overall equipment effectiveness. | Shop floor, OEE |
| Quality | Inspections, nonconformance reports (NCRs), corrective and preventive actions (CAPAs), statistical process control, and certificates. | Quality, NCR/CAPA, SPC |
| Purchasing and Suppliers | Suppliers, scorecards, requests for quotation, purchase orders, and receiving. | Suppliers, purchasing, receiving |
| Sales | Customers, quotes, sales orders, available-to-promise checks, and shipments. | Customers, quotes, sales orders, shipments |
| Warehouse | Pick lists, picking, packing, carriers, and the handoff from sales order to shipment. | Warehouse, shipments |
| Finance | Chart of accounts, journal entries, accounts payable and receivable, invoices, payments, and variance reporting. | Finance, journal, AP/AR, invoices |
| Human Resources | Employees, departments, shifts, attendance, and skills matrix for planning who can run what. | Employees, attendance, skills |
| Maintenance | Assets, preventive maintenance schedules, maintenance requests, and spare parts. | Maintenance |
| Engineering Change | Engineering change requests and orders (ECR/ECO) plus controlled documents. | Engineering |
| CRM | Leads, opportunities, and activities ahead of quotes and sales orders. | CRM |
| Reports | Report catalogue, parameterised runs, and CSV export for analysis outside the system. | Reports |
| Administration, RBAC, and Audit | Users, roles, audit log, settings, plants, search, notifications, and approvals. | Admin, audit, settings, search, notifications, approvals |
| Integrations, Import, and Export | Webhooks, entity import, CSV export, and reference data (units of measure, currencies, tax codes). | Settings, reports, import/export surfaces |


### 13. Inventory and items

Item master, stock positions, adjustments, locations, lots, cycle counts, ABC classification, and reorder signals.

**Primary workflows.** Create or edit an item; review on-hand, allocated, and available stock; post an adjustment with a reason; count a location; act on reorder and ABC views.

**Screens.** Inventory, item detail, locations, lots, cycle counts.

**Core records.** Item, stock position, location, lot, adjustment, cycle count.

**Status language.** Active, inactive, obsolete; lot: available, quarantine, consumed, expired.

**Guide.** See [docs/modules/inventory.md](docs/modules/inventory.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 14. Item detail and stock positions

Item master, stock positions, adjustments, locations, lots, cycle counts, ABC classification, and reorder signals.

**Primary workflows.** Create or edit an item; review on-hand, allocated, and available stock; post an adjustment with a reason; count a location; act on reorder and ABC views.

**Screens.** Inventory, item detail, locations, lots, cycle counts.

**Core records.** Item, stock position, location, lot, adjustment, cycle count.

**Status language.** Active, inactive, obsolete; lot: available, quarantine, consumed, expired.

**Guide.** See [docs/modules/inventory.md](docs/modules/inventory.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 15. Locations, lots, and cycle counts

Item master, stock positions, adjustments, locations, lots, cycle counts, ABC classification, and reorder signals.

**Primary workflows.** Create or edit an item; review on-hand, allocated, and available stock; post an adjustment with a reason; count a location; act on reorder and ABC views.

**Screens.** Inventory, item detail, locations, lots, cycle counts.

**Core records.** Item, stock position, location, lot, adjustment, cycle count.

**Status language.** Active, inactive, obsolete; lot: available, quarantine, consumed, expired.

**Guide.** See [docs/modules/inventory.md](docs/modules/inventory.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 16. Bills of material

Multi-level bills of material with revisions, where-used analysis, and cost rollup for finished goods and assemblies.

**Primary workflows.** Open a BOM; expand components; check where-used before changing a component; review rolled cost; create a revision instead of overwriting history.

**Screens.** BOM list, BOM detail.

**Core records.** BOM, BOM line, BOM revision, item.

**Status language.** Draft, released, superseded, obsolete.

**Guide.** See [docs/modules/bom.md](docs/modules/bom.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 17. Material requirements planning

Demand, planned orders, and shortages derived from sales demand, work orders, stock, lead times, and BOM explosion.

**Primary workflows.** Review demand; run MRP; inspect planned orders and shortages; convert a planned order only after planner review.

**Screens.** MRP demand, planned orders, shortages.

**Core records.** Demand line, planned order, shortage.

**Status language.** Planned, firmed, converted, cancelled.

**Guide.** See [docs/modules/mrp.md](docs/modules/mrp.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 18. Production and work orders

Work orders, routings, release control, capacity load, and the production schedule.

**Primary workflows.** Create a work order; review routing operations and work centers; release when material and capacity allow; track completion against schedule.

**Screens.** Work orders, schedule (Gantt), capacity.

**Core records.** Work order, routing, operation, work center.

**Status language.** Planned, released, in progress, on hold, completed, closed, cancelled.

**Guide.** See [docs/modules/production.md](docs/modules/production.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 19. Schedule and capacity

Work orders, routings, release control, capacity load, and the production schedule.

**Primary workflows.** Create a work order; review routing operations and work centers; release when material and capacity allow; track completion against schedule.

**Screens.** Work orders, schedule (Gantt), capacity.

**Core records.** Work order, routing, operation, work center.

**Status language.** Planned, released, in progress, on hold, completed, closed, cancelled.

**Guide.** See [docs/modules/production.md](docs/modules/production.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 20. Shop floor, downtime, and OEE

Operator clock events, material consumption, scrap, downtime reasons, and overall equipment effectiveness.

**Primary workflows.** Clock onto an operation; record consumption and scrap with reason codes; log downtime; review OEE by work center and period.

**Screens.** Shop floor, OEE.

**Core records.** Clock event, consumption, scrap record, downtime record.

**Status language.** Open, closed; downtime reason-coded.

**Guide.** See [docs/modules/shop-floor.md](docs/modules/shop-floor.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 21. Quality, inspections, and SPC

Inspections, nonconformance reports (NCRs), corrective and preventive actions (CAPAs), statistical process control, and certificates.

**Primary workflows.** Record an inspection; raise an NCR on failure; assign CAPA owners and due dates; read control charts before adjusting a process.

**Screens.** Quality, NCR/CAPA, SPC.

**Core records.** Inspection, NCR, CAPA, certificate, measurement.

**Status language.** Pending, passed, failed; NCR/CAPA: open, in progress, verified, closed.

**Guide.** See [docs/modules/quality.md](docs/modules/quality.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 22. Nonconformance and CAPA

Inspections, nonconformance reports (NCRs), corrective and preventive actions (CAPAs), statistical process control, and certificates.

**Primary workflows.** Record an inspection; raise an NCR on failure; assign CAPA owners and due dates; read control charts before adjusting a process.

**Screens.** Quality, NCR/CAPA, SPC.

**Core records.** Inspection, NCR, CAPA, certificate, measurement.

**Status language.** Pending, passed, failed; NCR/CAPA: open, in progress, verified, closed.

**Guide.** See [docs/modules/quality.md](docs/modules/quality.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 23. Suppliers and purchasing

Suppliers, scorecards, requests for quotation, purchase orders, and receiving.

**Primary workflows.** Maintain suppliers; issue an RFQ; raise and approve a purchase order; receive against it and inspect scorecard performance.

**Screens.** Suppliers, purchasing, receiving.

**Core records.** Supplier, RFQ, purchase order, receipt.

**Status language.** Draft, sent, approved, partially received, received, closed, cancelled.

**Guide.** See [docs/modules/purchasing.md](docs/modules/purchasing.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 24. Customers, quotes, and sales orders

Customers, quotes, sales orders, available-to-promise checks, and shipments.

**Primary workflows.** Maintain customers; quote with validity dates; convert to a sales order; check ATP before promising a date; ship against the order.

**Screens.** Customers, quotes, sales orders, shipments.

**Core records.** Customer, quote, sales order, shipment.

**Status language.** Quote: draft, sent, accepted, expired. Order: open, allocated, shipped, invoiced, closed.

**Guide.** See [docs/modules/sales.md](docs/modules/sales.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 25. Warehouse, picking, packing, and shipments

Pick lists, picking, packing, carriers, and the handoff from sales order to shipment.

**Primary workflows.** Generate a pick list; confirm picks by location and lot; pack with weights and carrier; release the shipment.

**Screens.** Warehouse, shipments.

**Core records.** Pick list, pick line, package, carrier.

**Status language.** Pending, picking, picked, packed, shipped.

**Guide.** See [docs/modules/warehouse.md](docs/modules/warehouse.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 26. Finance and general ledger

Chart of accounts, journal entries, accounts payable and receivable, invoices, payments, and variance reporting.

**Primary workflows.** Review accounts; post balanced journal entries; age AP/AR; issue invoices; record payments; investigate variance.

**Screens.** Finance, journal, AP/AR, invoices.

**Core records.** Account, journal entry, invoice, payment.

**Status language.** Draft, posted, reversed; invoice: draft, issued, part-paid, paid, overdue, void.

**Guide.** See [docs/modules/finance.md](docs/modules/finance.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 27. Accounts payable, receivable, and invoices

Chart of accounts, journal entries, accounts payable and receivable, invoices, payments, and variance reporting.

**Primary workflows.** Review accounts; post balanced journal entries; age AP/AR; issue invoices; record payments; investigate variance.

**Screens.** Finance, journal, AP/AR, invoices.

**Core records.** Account, journal entry, invoice, payment.

**Status language.** Draft, posted, reversed; invoice: draft, issued, part-paid, paid, overdue, void.

**Guide.** See [docs/modules/finance.md](docs/modules/finance.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 28. Human resources and skills

Employees, departments, shifts, attendance, and skills matrix for planning who can run what.

**Primary workflows.** Maintain employees and departments; plan shifts; record attendance; review skills coverage before assigning work.

**Screens.** Employees, attendance, skills.

**Core records.** Employee, department, shift, attendance, skill.

**Status language.** Active, on leave, terminated; skill levels are operator-defined.

**Guide.** See [docs/modules/hr.md](docs/modules/hr.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 29. Maintenance and assets

Assets, preventive maintenance schedules, maintenance requests, and spare parts.

**Primary workflows.** Register assets; schedule preventive work; raise and triage requests; check spares before scheduling downtime.

**Screens.** Maintenance.

**Core records.** Asset, schedule, request, spare part.

**Status language.** Operational, down, in maintenance, retired; request: open, scheduled, done.

**Guide.** See [docs/modules/maintenance.md](docs/modules/maintenance.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 30. Engineering change and documents

Engineering change requests and orders (ECR/ECO) plus controlled documents.

**Primary workflows.** Raise an ECR; assess impact including where-used; approve an ECO; attach controlled documents with revisions.

**Screens.** Engineering.

**Core records.** ECR, ECO, document.

**Status language.** Submitted, under review, approved, rejected, implemented.

**Guide.** See [docs/modules/engineering.md](docs/modules/engineering.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 31. CRM: leads, opportunities, and activities

Leads, opportunities, and activities ahead of quotes and sales orders.

**Primary workflows.** Capture a lead; qualify it into an opportunity; log activities; hand a won opportunity to sales quoting.

**Screens.** CRM.

**Core records.** Lead, opportunity, activity.

**Status language.** Lead: new, qualified, disqualified. Opportunity: open, won, lost.

**Guide.** See [docs/modules/crm.md](docs/modules/crm.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 32. Reports and exports

Report catalogue, parameterised runs, and CSV export for analysis outside the system.

**Primary workflows.** Pick a report; set parameters; run it; export CSV and reconcile totals back to the owning module.

**Screens.** Reports.

**Core records.** Report definition, report run.

**Status language.** Queued, running, complete, failed.

**Guide.** See [docs/modules/reports.md](docs/modules/reports.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

### 33. Administration, RBAC, audit, and settings

Users, roles, audit log, settings, plants, search, notifications, and approvals.

**Primary workflows.** Assign least-privilege roles; review the audit log; change settings deliberately; decide approvals with a recorded reason.

**Screens.** Admin, audit, settings, search, notifications, approvals.

**Core records.** User, role, audit entry, setting, plant, approval.

**Status language.** Active, disabled; approval: pending, approved, rejected.

**Guide.** See [docs/modules/admin.md](docs/modules/admin.md) for the full operator guide, validation rules, and troubleshooting. API routes for this area are documented in [docs/api-reference.md](docs/api-reference.md).

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Architecture

### 34. System context

Czernova ERP sits between the people who run a plant and the records that prove what happened. Operators, planners, buyers, quality, and finance use the web console; the API owns rules and persistence; webhooks and CSV move data to and from neighbouring systems. There is no hidden hosted tier: the deployment you run is the system.

### 35. Container architecture

Two deployable containers, web and API, plus a database. The web container serves the built React console through nginx; the API container runs ASP.NET Core; PostgreSQL is the canonical store in the target topology. Docker Compose wires them on ports 8082 (web) and 5080 (API).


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

### Tech stack

| Layer | Technology |
|---|---|
| Frontend | React 18, Vite 5, TypeScript |
| Backend | C# ASP.NET Core minimal APIs (.NET 8 target) |
| Shared contracts | TypeScript package mirroring API DTOs |
| Database (target) | PostgreSQL |
| Web serving | nginx (Docker), Vite dev server locally |
| Tests | xUnit (API), frontend test runner, manual QA checklist |
| API style | REST JSON, `/api/v1`, RFC 9457 problem details |


### 36. Request lifecycle

Browser request, nginx, API endpoint, validation, service-layer business rules, domain invariants, data layer, response DTO. Errors return as RFC 9457 problem details with a correlation id. Mutations that move stock or money check the idempotency key before posting, and every significant change writes an audit entry.

### 37. Layering rules

Endpoints parse and delegate; they contain no business rules. Services own transactions and rules. Domain types own invariants. Data owns persistence. DTOs are the only shapes that cross the wire, and `packages/shared` mirrors them for TypeScript. A rule that appears in two layers is a bug: remove the duplicate, keep the backend copy.

### 38. Offline and degraded behaviour

If the API is unreachable the console loads labelled demo data and says so. If a single module request fails, that panel shows an error state with retry; the rest of the console keeps working. Degraded is always visible, never silent.

### 39. Integration points

Webhooks for outbound events, CSV import and export per entity, reference data endpoints for units of measure, currencies, and tax codes, and a versioned REST API (`/api/v1`) for everything else. See [docs/import-export.md](docs/import-export.md).

### 40. Architecture decisions

Significant decisions are recorded as ADRs in [docs/adr](docs/adr): stack choices, layering, idempotency, problem details, demo fallback, design system, and data ownership. Read them before proposing a structural change.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Frontend

### 41. React application structure

React 18, Vite 5, TypeScript. Views live per module, shared components (data table, forms, charts, KPI cards, status pills, toasts, modal and sheet) are reused everywhere, and `src/config/product.ts` holds the product name constant. The API client centralises base URL, error parsing, and demo fallback.

### 42. Routing and views

25+ views: dashboard, inventory, item detail, locations, lots, cycle counts, BOM and BOM detail, MRP, work orders, schedule Gantt, capacity, shop floor, OEE, quality, NCR/CAPA, SPC, suppliers, purchasing, receiving, customers, quotes, sales orders, shipments, warehouse, finance, journal, AP/AR, invoices, employees, attendance, skills, maintenance, engineering, CRM, reports, admin, audit, settings, search results, notifications, approvals, help, legal, onboarding, and a real 404.

### 43. Shared components

One `DataTable` with sorting, filtering, and pagination; shared form controls with inline validation; line, bar, donut, Gantt, and SPC control charts; KPI cards; status pills with one vocabulary; toasts that only claim what the server confirmed; modal and sheet patterns for create and edit flows.

### 44. Command palette and keyboard shortcuts

Ctrl+K opens the command palette for navigation and global search. List views support keyboard movement, forms keep visible focus, and shortcuts are documented in the help view. Anything reachable by mouse in a core workflow is reachable by keyboard.

### 45. State, data fetching, and demo fallback

Server state is fetched per view through the API client; local state holds filters, selection, and form drafts. On API failure the client serves seeded demo data and raises the demo badge. Demo writes never masquerade as server writes.

### 46. Responsive behaviour

Desktop-first and dense, because ERP work is comparison work, but every view remains usable at tablet and phone widths: sidebar collapses, tables scroll within their card, and primary actions stay reachable. Mobile-first accessibility rules still apply to touch targets and focus order.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Backend

### 47. ASP.NET Core structure

ASP.NET Core minimal APIs, layered as `Endpoints/`, `Services/`, `Domain/`, `Data/`, `Dtos/`, `Validation/`, `Middleware/`, and `Configuration/`. Solution `apps/api/CzernovaErp.sln`, API project `CzernovaErp.Api`, xUnit tests in `CzernovaErp.Api.Tests`. Namespaces use the `CzernovaErp.*` prefix.

### 48. Endpoints and services

Endpoints are thin route groups per module under `/api/v1`. Services implement the rules: stock availability, BOM explosion and cost rollup, MRP netting, ATP, OEE, scorecards, journal balancing, and approval decisions. If a number matters, a service computes it.

### 49. Domain and validation

Domain entities guard their invariants: no negative available stock without an adjustment record, no unbalanced journal, no receiving more than ordered beyond tolerance, no closing a CAPA without verification. Validation runs before services and returns field-level problem details.

### 50. Middleware and error handling

Middleware provides problem-details error mapping, correlation ids, idempotency-key handling on order, purchase order, shipment, and invoice creation, audit capture, and request logging. Stack traces never reach the client.

### 51. Configuration and product options

Options bind from environment and `appsettings` files. `ProductOptions` carries the display name (default "Czernova ERP"), demo-mode flags, and plant defaults. Secrets come from environment or a secret manager only, never from source.

### 52. Background and scheduled work

MRP runs, report runs, webhook delivery, and notification generation are modelled as explicit operations with visible status, so a failed run is a record you can inspect, not a log line you hope exists. Scheduling beyond on-demand runs is a deployment concern documented in the runbook.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Data

### 53. Data model overview

Items, stock positions, locations, and lots anchor operations; BOMs connect items; work orders, purchase orders, and sales orders move stock; inspections, NCRs, and CAPAs guard quality; accounts, journals, invoices, and payments record money; employees, assets, documents, leads, and audit entries complete the picture. Full detail in [docs/data-model.md](docs/data-model.md).

### 54. Entity relationships

The ERD below shows the core relationships. Every transactional record references master data by id, carries plant scope where relevant, and keeps created/updated audit fields.


```mermaid
erDiagram
  PLANT ||--o{ LOCATION : contains
  ITEM ||--o{ STOCK_POSITION : stocked_as
  LOCATION ||--o{ STOCK_POSITION : holds
  ITEM ||--o{ LOT : tracked_by
  ITEM ||--o{ BOM : defined_by
  BOM ||--o{ BOM_LINE : contains
  ITEM ||--o{ BOM_LINE : component
  WORK_ORDER }o--|| ITEM : produces
  WORK_ORDER ||--o{ OPERATION : routed_through
  WORK_CENTER ||--o{ OPERATION : performs
  SUPPLIER ||--o{ PURCHASE_ORDER : receives
  PURCHASE_ORDER ||--o{ RECEIPT : fulfilled_by
  CUSTOMER ||--o{ SALES_ORDER : places
  SALES_ORDER ||--o{ SHIPMENT : fulfilled_by
  ITEM ||--o{ INSPECTION : inspected
  INSPECTION ||--o{ NCR : may_raise
  NCR ||--o{ CAPA : corrected_by
  EMPLOYEE }o--|| DEPARTMENT : belongs_to
  ASSET ||--o{ MAINTENANCE_REQUEST : needs
  ACCOUNT ||--o{ JOURNAL_LINE : posted_in
  CUSTOMER ||--o{ INVOICE : billed
  USER ||--o{ AUDIT_ENTRY : recorded
```


### 55. Seed data design

Seed data is deterministic, sample, and labelled. It exists so every screen, chart, filter, and status can be exercised without a customer database. Seed generation uses fixed values and 2026 dates; it never samples real companies or people.

### 56. Identifiers, statuses, and audit fields

Records carry stable ids, human-readable numbers where operators need them (work order, purchase order, invoice), a status from the module vocabulary, plant scope, and created/updated by/at fields. Status transitions are validated server-side; the UI pill is a rendering, not the rule.

### 57. Import, export, and data ownership

CSV export is available per entity and per report. Import validates before applying and reports row-level errors. Your data is yours: export is a first-class feature, not a support ticket. See [docs/import-export.md](docs/import-export.md).

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## API

### 58. API conventions

REST over JSON under `/api/v1`. Plural resource names, ids in the path, query parameters for search and filters, CSV endpoints returning `text/csv`. The full route-by-route reference is [docs/api-reference.md](docs/api-reference.md).

### 59. Authentication and authorization model

The API is designed for authenticated users with role-based permissions per module and action (view, create, edit, approve, post, administer). The demo runs without real credentials and says so; a production deployment must put real authentication in front of the API and enforce roles server-side. See [docs/rbac.md](docs/rbac.md) and [docs/security.md](docs/security.md).

### 60. Idempotency

`POST` creation of sales orders, purchase orders, shipments, and invoices accepts an `Idempotency-Key` header. Replaying the same key with the same payload returns the original result instead of creating a duplicate. Clients generate one key per user intent and reuse it on retry.

### 61. Problem details errors

Errors follow RFC 9457 problem details: `type`, `title`, `status`, `detail`, plus field errors for validation and a correlation id for support. The frontend renders these honestly; it does not convert a 422 into a generic failure or a failure into success.

### 62. Pagination, filtering, and search

List endpoints accept search text and module filters; `GET /api/v1/search?q=` searches across modules for the command palette and top bar. Tables paginate client-side over fetched pages and keep filter state in the view.

### 63. API summary table

The table below summarises route groups. Every individual route, method, and purpose is documented in [docs/api-reference.md](docs/api-reference.md).


| Group | Base routes | Purpose |
|---|---|---|
| Health and dashboard | `/health`, `/dashboard/kpis`, `/dashboard/charts` | Liveness and computed KPIs |
| Inventory | `/items`, `/inventory/*` | Items, stock, locations, lots, counts, ABC, reorder |
| BOM | `/boms` | Multi-level BOMs, where-used, cost rollup, revisions |
| MRP | `/mrp/*` | Demand, planned orders, shortages, run |
| Production | `/work-orders`, `/routings`, `/capacity`, `/schedule` | Work orders and capacity |
| Shop floor | `/shopfloor/*` | Clock, consumption, scrap, downtime, OEE |
| Quality | `/inspections`, `/ncrs`, `/capas`, `/quality/*` | Inspections, NCR/CAPA, SPC, certificates |
| Purchasing | `/suppliers`, `/rfqs`, `/purchase-orders` | Suppliers, RFQs, POs, receiving |
| Sales | `/customers`, `/quotes`, `/sales-orders`, `/shipments`, `/sales/atp/{itemId}` | Quote to shipment, ATP |
| Warehouse | `/warehouse/*` | Pick lists, pick, pack, carriers |
| Finance | `/finance/*` | Accounts, journal, AP, AR, invoices, payments, variance |
| HR | `/employees`, `/departments`, `/hr/*` | Employees, shifts, attendance, skills |
| Maintenance | `/assets`, `/maintenance/*` | Assets, schedules, requests, spares |
| Engineering | `/ecrs`, `/ecos`, `/documents` | Change control and documents |
| CRM | `/leads`, `/opportunities`, `/activities` | Pipeline before quoting |
| Reports | `/reports`, `/reports/run`, `/reports/export/{id}.csv` | Catalogue, runs, CSV |
| Admin | `/users`, `/roles`, `/audit-log`, `/settings`, `/plants` | RBAC, audit, settings |
| Integrations | `/webhooks`, `/import/{entity}`, `/export/{entity}.csv` | Webhooks and data movement |
| Search and workflow | `/search`, `/notifications`, `/approvals` | Global search, notifications, approvals |
| Reference | `/reference/uom`, `/reference/currencies`, `/reference/tax-codes` | Reference data |


<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Design

### 64. Black liquid glass design system

Black liquid glass: deep black surfaces, translucent layered panels, soft specular edges, and restrained accent colour reserved for status and action. Density first, decoration last. Full tokens and rules in [docs/design-system.md](docs/design-system.md).

### 65. Typography and density

A compact type scale tuned for tables and forms, tabular numerals for quantities and money, and line heights that keep dense grids scannable. Headings orient; they do not shout.

### 66. Status language and colour

One status vocabulary across modules, rendered as pills. Colour means state, never decoration: neutral for draft, blue for in progress, green only for confirmed good outcomes, amber for attention, red for failure or hold. Green is earned by server confirmation, never by a click.

### 67. Forms, tables, and charts

Forms validate inline and summarise server field errors. Tables sort, filter, and paginate with sticky headers. Charts (line, bar, donut, Gantt, SPC control) label axes and units, and every chart number traces to a record list.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Getting Started

### 68. Prerequisites

Node.js 20+ and npm for the frontend. .NET 8 SDK for the API. Docker with Compose for the container path. Git. Commands below are written for Git Bash on Windows and work the same in macOS and Linux shells.

### 69. Clone and install

Clone the repository and install frontend dependencies. The API restores NuGet packages on first build.


```bash
git clone https://github.com/Czerny-Systems/czernova-erp.git
cd czernova-erp
npm install
npm --prefix apps/web install
```


### 70. Run the frontend

Start the Vite dev server on port 5173. Without the API it runs in labelled demo mode; with the API running it uses live data.


```bash
npm run dev:web
# open http://localhost:5173
```


### 71. Run the API

Start the ASP.NET Core API on port 5080, then check `GET /api/v1/health`.


```bash
dotnet run --project apps/api/CzernovaErp.Api
curl http://localhost:5080/api/v1/health
```


### 72. Run with Docker Compose

Compose builds and runs web on 8082 and API on 5080. Open http://localhost:8082.


```bash
docker compose up --build
# web: http://localhost:8082   api: http://localhost:5080/api/v1/health
docker compose down
```


### 73. First walkthrough

Start on the dashboard, note the demo badge, open Inventory and sort by available stock, run MRP and read the shortages, open a released work order, check the shop-floor OEE view, raise nothing, change nothing you cannot explain, then read the finance AP/AR aging. That loop touches every layer of the system.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Configuration

### 74. Environment variables

See the table below. Frontend variables are build-time (`VITE_` prefix); backend variables are runtime. Never commit a real secret; `.env` files are git-ignored.


| Variable | Where | Default | Purpose |
|---|---|---|---|
| `VITE_API_BASE` | Frontend build | `http://localhost:5080` | API origin the console calls |
| `ASPNETCORE_URLS` | API runtime | `http://+:5080` in Docker | Bind address and port |
| `ASPNETCORE_ENVIRONMENT` | API runtime | `Production` in Docker | Environment name |
| `ConnectionStrings__Default` | API runtime | unset in demo | PostgreSQL connection string |
| `Product__Name` | API runtime | `Czernova ERP` | Display name override |
| `Demo__Enabled` | API runtime | environment dependent | Seeded demo behaviour |


### 75. Frontend configuration

`VITE_API_BASE` sets the API origin (default `http://localhost:5080`). The product display name is the `PRODUCT_NAME` constant in `apps/web/src/config/product.ts`.

### 76. Backend configuration

Port, connection strings, demo-mode flags, and `ProductOptions` bind from environment variables and `appsettings` files. Production secrets belong in the environment or a secret manager.

### 77. Ports and URLs

Frontend dev 5173, API 5080, Docker web 8082. API base path `/api/v1`. Health at `GET /api/v1/health`.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Testing

### 78. Test strategy

Unit tests for domain rules and services, integration tests for endpoints, frontend tests for shared components and critical flows, and a manual QA checklist for click paths automation cannot see. Detail in [docs/testing.md](docs/testing.md).

### 79. Frontend tests

Component and flow tests run through the root `test:web` script. A green build is not a tested flow; see the manual checklist.

### 80. Backend tests

xUnit tests in `CzernovaErp.Api.Tests` cover services, validation, and endpoint behaviour. Run them with `dotnet test` once a .NET SDK is available; see the compile-status note under Honesty and Scope.

### 81. Manual QA checklist

Click every primary action in the changed module, follow outward links, verify error states by stopping the API, confirm the demo badge appears, and check keyboard-only completion of one create flow. Record what you verified and what you did not.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Deployment

### 82. Deployment topology

Web container behind TLS at your reverse proxy, API container reachable only through the proxy or private network, PostgreSQL with backups. Compose is the reference topology for evaluation and small deployments. Detail in [docs/deployment.md](docs/deployment.md).

### 83. Docker images

`apps/web/Dockerfile` builds the console and serves it with nginx, including SPA fallback and security headers. The API image builds the ASP.NET Core project. Pin base images and rebuild on dependency updates.

### 84. Reverse proxy and TLS

Terminate TLS at the proxy, forward `/api/` to the API service, serve the console at `/`, set HSTS, and keep the API port off the public internet where possible.

### 85. Release checklist

Tests green, migrations reviewed, seed/demo mode off for production, secrets rotated from any shared defaults, backups verified by a restore, audit log reviewed after first login, and the honesty notes re-read before anyone calls it production.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Releases and Packages

Current release: **Czernova ERP v1.0.0** (tag `v1.0.0`, 2026-12-31). Release notes live in [RELEASE-v1.0.0.md](RELEASE-v1.0.0.md), and the full history is in [CHANGELOG.md](CHANGELOG.md).

- Releases: https://github.com/Czerny-Systems/czernova-erp/releases
- Packages: https://github.com/orgs/Czerny-Systems/packages
- Built by [Czerny Systems](https://www.czernysystems.com). Canonical link: https://www.czernysystems.com

### Packages

| Package | Registry | Version | What it is |
|---|---|---|---|
| `@czerny-systems/czernova-shared` | GitHub Packages (npm) | 1.0.0 | Shared TypeScript contracts: entity shapes, enums, API envelopes, and the `/api/v1` route table, compiled ESM with type declarations |
| `CzernySystems.CzernovaErp.Api` | GitHub Packages (NuGet) | 1.0.0 | The ASP.NET Core (.NET 8) manufacturing ERP API |

Install the npm package (GitHub Packages requires authentication even for public packages; use a token with `read:packages` and never commit it):

```ini
# .npmrc
@czerny-systems:registry=https://npm.pkg.github.com
//npm.pkg.github.com/:_authToken=${GITHUB_TOKEN}
```

```bash
npm install @czerny-systems/czernova-shared@1.0.0
```

Install the NuGet package (add the GitHub Packages source once, with your GitHub username and a token with `read:packages`):

```bash
dotnet nuget add source https://nuget.pkg.github.com/Czerny-Systems/index.json --name github-czerny-systems --username YOUR_GITHUB_USERNAME --password YOUR_GITHUB_TOKEN --store-password-in-clear-text
dotnet add package CzernySystems.CzernovaErp.Api --version 1.0.0
```

Pack either package locally from a clone:

```bash
cd packages/shared && npm install && npm run build && npm pack
dotnet pack apps/api/CzernovaErp.Api/CzernovaErp.Api.csproj --configuration Release --output release-artifacts
```

### Release automation and its activation status

Two workflow files ship in this repository: `.github/workflows/release.yml` (frontend test/build, `dotnet build`/`test`/`pack`, artifacts attached to the GitHub release) and `.github/workflows/publish-packages.yml` (npm and NuGet publication to GitHub Packages with `GITHUB_TOKEN` and `packages: write` permission), both triggered by a `v*` tag or a published release.

Honest activation note: the source snapshot tooling used to publish this repository cannot write `.github/workflows/*` files (the GitHub App behind it does not hold the workflows permission), so the workflow files may not be present on GitHub yet even though they are in the source tree. Until a maintainer with workflow permission commits them (or uploads them through the GitHub web editor), releases and packages are published manually following `RELEASE-v1.0.0.md`; no automation is claimed to be running before that step is verified on GitHub. The same applies to the `v1.0.0` tag and GitHub release itself, which are created from the releases page linked above.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Security

### 86. Security model

Zero-trust posture: authenticate every user, authorize every action server-side, validate every input, audit every significant change, and assume the network is hostile. Detail in [docs/security.md](docs/security.md).

### 87. Secrets and configuration hygiene

Secrets live in environment variables or a secret manager. They never appear in source, screenshots, issues, or this README. Rotate anything that was ever shared in plain text.

### 88. Input validation and output encoding

The API validates types, ranges, references, and status transitions; the frontend encodes output and treats imported CSV as untrusted data. File and document handling must validate type and size before storage.

### 89. Audit, approvals, and least privilege

Roles grant the minimum module actions a job needs. Approvals record decider, decision, and reason. The audit log is append-only from the application's perspective and reviewable in the admin module.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Accessibility

### 90. Accessibility commitments

Keyboard-complete core workflows, visible focus, labelled controls, sufficient contrast on glass surfaces, status conveyed by text as well as colour, and charts with data-table alternatives. Detail in [docs/accessibility.md](docs/accessibility.md).

### 91. Keyboard and focus management

Ctrl+K command palette, logical tab order, focus trapped in modals and returned on close, skip-to-content where the layout needs it, and no keyboard traps in tables or charts.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Performance

### 92. Performance targets

Targets, not measurements: dashboard first meaningful paint under 2 seconds on a mid-range laptop over a local network, list interactions under 200 ms after data load, MRP run over the seed catalogue under 5 seconds. These are goals to verify with measurement, labelled as targets until then. See [docs/performance.md](docs/performance.md).

### 93. Performance practices

Paginate lists, avoid N+1 queries in services, index foreign keys and status columns, cache reference data, keep chart payloads aggregated server-side, and measure before optimising.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Operations

### 94. Health checks and observability

`GET /api/v1/health` for liveness, structured logs with correlation ids, audit log for business events, and webhook delivery status for integrations. Detail in [docs/operations-runbook.md](docs/operations-runbook.md).

### 95. Backup, restore, and recovery

Back up the database on a schedule, test restores, and keep exports of critical entities. A backup that has never been restored is a hope, not a backup.

### 96. Operations runbook summary

The runbook covers startup order, health verification, common incidents (API down, demo badge unexpectedly on, webhook failures, MRP run failure, locked approvals), and escalation. See [docs/operations-runbook.md](docs/operations-runbook.md).

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Honesty and Scope

### 97. Demo and simulation labelling

This is sample dataset, labelled in the UI header, the top-bar badge, screenshots, and this README. Apex Fabrication Works, its plants, people, suppliers, and customers do not exist. KPIs are computed from seed data, never invented.

### 98. Certification and regulated production

Czernova ERP is not certified for regulated production environments (for example medical device, aerospace, or pharmaceutical manufacturing under formal quality-system regulation). Operators must validate the system against their own quality, traceability, and record-keeping requirements before relying on it for regulated work. Nothing in this repository is a compliance claim.

### 99. Known limitations and compile status

**Compile status, plainly:** the frontend is built and tested (177/177 Vitest tests passing, production build clean). The C# API was authored in an environment without a .NET SDK, so it is complete and inspection-checked but **not yet compiled**; `dotnet build` and `dotnet test` on a machine with .NET 8 are the verdict before any production claim. The frontend demo fallback is a demonstration aid, not an offline-first sync engine. Authentication and role enforcement must be completed and verified for any real deployment. Performance figures are targets until measured.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Roadmap

### 100. Roadmap

See [docs/roadmap.md](docs/roadmap.md). Near-term themes: compile-and-test hardening of the API, real authentication and RBAC enforcement, PostgreSQL persistence with migrations, deeper MRP and capacity logic, barcode-friendly warehouse flows, and measured performance baselines. Roadmap items are intentions, not commitments or dates promised to customers, because there are no customers yet.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## Contributing

### 101. Contributing

See [docs/contributing.md](docs/contributing.md). In short: open an issue first for structural changes, keep one source of truth per fact, add tests with behaviour changes, never commit secrets or real company data, and keep documentation honest. Use the issue and pull request templates in `.github/`.

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>

## License and About

### 102. License

MIT. See [LICENSE](LICENSE). Copyright (c) 2026 Czerny Systems.

### 103. About Czerny Systems

Czernova ERP is built by [Czerny Systems](https://www.czernysystems.com), a software studio in Derry, New Hampshire building custom web and mobile applications, cloud architecture, API and system integration, and workflow automation. The canonical link is https://www.czernysystems.com.

---

Built by [Czerny Systems](https://www.czernysystems.com). Canonical link: https://www.czernysystems.com

<p align="center"><a href="#table-of-contents"><img src="docs/assets/back-to-top.svg" alt="⬆ Back to top" width="180"/></a></p>
