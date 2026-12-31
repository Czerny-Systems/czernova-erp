# @czerny-systems/czernova-shared

Shared TypeScript contracts for **Czernova ERP** by [Czerny Systems](https://www.czernysystems.com): entity shapes, enums, API envelopes, and the `/api/v1` route table, mirroring the ASP.NET Core API DTOs. One source of truth for the shapes the React console and any other client exchange with the API.

- Version: 1.0.0
- License: MIT
- Repository: https://github.com/Czerny-Systems/czernova-erp (directory `packages/shared`)
- Releases: https://github.com/Czerny-Systems/czernova-erp/releases
- Packages: https://github.com/orgs/Czerny-Systems/packages

## Install

This package is published to GitHub Packages. Point the `@czerny-systems` scope at the GitHub registry in your project's `.npmrc`:

```ini
@czerny-systems:registry=https://npm.pkg.github.com
```

GitHub Packages requires authentication even for public packages. Add a token with `read:packages` scope (never commit it):

```ini
//npm.pkg.github.com/:_authToken=${GITHUB_TOKEN}
```

Then:

```bash
npm install @czerny-systems/czernova-shared@1.0.0
```

## Usage

```ts
import { API_ROUTES, UOMS, ORDER_STATUSES } from "@czerny-systems/czernova-shared";
import type { Item, WorkOrder, PurchaseOrder } from "@czerny-systems/czernova-shared";
```

The package ships compiled ESM (`dist/index.js`) with TypeScript declarations (`dist/index.d.ts`). It has no runtime dependencies and requires Node.js 20+ (or any modern bundler).

## What is inside

| Area | Contents |
|---|---|
| Entities | Item, stock, locations, lots, cycle counts; BOM, MRP demand, planned orders, work centers, work orders, routings, downtime, OEE; inspections, NCR, CAPA, SPC; suppliers, RFQs, purchase orders; customers, quotes, sales orders, shipments, pick lists; GL accounts, journal entries, AP/AR, invoices; employees, attendance, skills; assets and maintenance; engineering change; CRM; administration |
| Enums | Units of measure, item types, order statuses, quality statuses, priorities |
| API | Response envelopes and the `/api/v1` route constants |
| Primitives | `ID`, `ISODate`, `Currency`, and the shared `Audited` fields |

## Honesty notes

These are contracts, not a running system. The demo company data in Czernova ERP (Apex Fabrication Works) is sample data and is labelled as such in the product. Czernova ERP is not certified for regulated production; operator validation is required before any regulated use. See the repository README, "Honesty and Scope", for the full statement.

Built by [Czerny Systems](https://www.czernysystems.com). Canonical link: https://www.czernysystems.com
