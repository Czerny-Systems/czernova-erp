# Czernova ERP API Reference

Base path: `/api/v1`. All request and response bodies are JSON unless a route says CSV. Errors use RFC 9457 problem details. Creation of sales orders, purchase orders, shipments, and invoices accepts an `Idempotency-Key` header; replaying a key returns the original result.

## Conventions

- **Versioning:** the major version is in the path. Breaking changes get a new version; additive fields do not.
- **Identifiers:** ids are opaque strings in paths. Human-readable document numbers are response fields, not keys.
- **Search and filters:** list routes accept `q` for text search plus module filters documented per group in the module guides.
- **Errors:** `400` validation with field errors, `401` unauthenticated, `403` forbidden by role, `404` not found, `409` conflict (including idempotency payload mismatch and invalid status transition), `422` business rule violation.
- **Audit:** mutations record actor, timestamp, and reason where the workflow requires one.
- **Demo mode:** with no API reachable the frontend serves labelled demo data instead of calling these routes; that fallback is a client behaviour, not an API mode.

## Problem details example

```json
{
  "type": "https://www.czernysystems.com/problems/validation",
  "title": "Validation failed",
  "status": 400,
  "detail": "Quantity must be greater than zero.",
  "correlationId": "01J...",
  "errors": { "quantity": ["Quantity must be greater than zero."] }
}
```

## Health and dashboard

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/health` | Liveness and version check |  |
| GET | `/api/v1/dashboard/kpis` | Computed KPI cards for the dashboard |  |
| GET | `/api/v1/dashboard/charts` | Aggregated series for dashboard charts |  |
## Inventory

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/items` | List items with search and filters |  |
| POST | `/api/v1/items` | Create an item |  |
| GET | `/api/v1/items/{id}` | Get one item |  |
| PUT | `/api/v1/items/{id}` | Update an item |  |
| DELETE | `/api/v1/items/{id}` | Deactivate or delete an item |  |
| GET | `/api/v1/items/{id}/stock` | Stock positions for an item by plant and location |  |
| POST | `/api/v1/inventory/adjustments` | Post a stock adjustment with reason |  |
| GET | `/api/v1/inventory/locations` | List stock locations |  |
| GET | `/api/v1/inventory/lots` | List lots with status and expiry |  |
| POST | `/api/v1/inventory/cycle-counts` | Record a cycle count |  |
| GET | `/api/v1/inventory/abc` | ABC classification by value and movement |  |
| GET | `/api/v1/inventory/reorder` | Items at or below reorder point |  |
## BOM

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/boms` | List bills of material |  |
| POST | `/api/v1/boms` | Create a BOM |  |
| GET | `/api/v1/boms/{id}` | Get a BOM with component lines |  |
| GET | `/api/v1/boms/{id}/where-used` | Items and BOMs that use this BOM or component |  |
| GET | `/api/v1/boms/{id}/cost-rollup` | Rolled material cost through all levels |  |
| POST | `/api/v1/boms/{id}/revisions` | Create a new BOM revision |  |
## MRP

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/mrp/demand` | Gross demand by item and period |  |
| GET | `/api/v1/mrp/planned-orders` | Planned orders from the last run |  |
| GET | `/api/v1/mrp/shortages` | Shortages requiring planner action |  |
| POST | `/api/v1/mrp/run` | Run MRP netting and explosion |  |
## Production

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/work-orders` | List work orders |  |
| POST | `/api/v1/work-orders` | Create a work order |  |
| GET | `/api/v1/work-orders/{id}` | Get one work order |  |
| PUT | `/api/v1/work-orders/{id}` | Update a work order |  |
| POST | `/api/v1/work-orders/{id}/release` | Release a work order to the floor |  |
| GET | `/api/v1/routings` | List routings and operations |  |
| GET | `/api/v1/capacity` | Work-center capacity load |  |
| GET | `/api/v1/schedule` | Production schedule for Gantt rendering |  |
## Shop floor

| Method | Route | Purpose | Notes |
|---|---|---|---|
| POST | `/api/v1/shopfloor/clock` | Clock on or off an operation |  |
| POST | `/api/v1/shopfloor/consumption` | Record material consumption |  |
| POST | `/api/v1/shopfloor/scrap` | Record scrap with reason code |  |
| GET | `/api/v1/shopfloor/downtime` | Downtime records by work center |  |
| GET | `/api/v1/shopfloor/oee` | OEE by work center and period |  |
## Quality

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/inspections` | List inspections |  |
| POST | `/api/v1/inspections` | Record an inspection |  |
| GET | `/api/v1/ncrs` | List nonconformance reports |  |
| POST | `/api/v1/ncrs` | Raise an NCR |  |
| GET | `/api/v1/capas` | List corrective and preventive actions |  |
| POST | `/api/v1/capas` | Create a CAPA |  |
| GET | `/api/v1/quality/spc/{itemId}` | SPC measurements and control limits for an item |  |
| GET | `/api/v1/quality/certificates` | Quality certificates |  |
## Purchasing

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/suppliers` | List suppliers |  |
| POST | `/api/v1/suppliers` | Create a supplier |  |
| GET | `/api/v1/suppliers/{id}/scorecard` | Supplier delivery and quality scorecard |  |
| GET | `/api/v1/rfqs` | List requests for quotation |  |
| POST | `/api/v1/rfqs` | Create an RFQ |  |
| GET | `/api/v1/purchase-orders` | List purchase orders |  |
| POST | `/api/v1/purchase-orders` | Create a purchase order (idempotency-key supported) | Idempotency-Key supported |
| POST | `/api/v1/purchase-orders/{id}/receive` | Receive goods against a purchase order |  |
## Sales

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/customers` | List customers |  |
| POST | `/api/v1/customers` | Create a customer |  |
| GET | `/api/v1/quotes` | List quotes |  |
| POST | `/api/v1/quotes` | Create a quote |  |
| GET | `/api/v1/sales-orders` | List sales orders |  |
| POST | `/api/v1/sales-orders` | Create a sales order (idempotency-key supported) | Idempotency-Key supported |
| GET | `/api/v1/sales/atp/{itemId}` | Available-to-promise for an item |  |
| GET | `/api/v1/shipments` | List shipments |  |
| POST | `/api/v1/shipments` | Create a shipment (idempotency-key supported) | Idempotency-Key supported |
## Warehouse

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/warehouse/pick-lists` | Open pick lists |  |
| POST | `/api/v1/warehouse/pick` | Confirm picks |  |
| POST | `/api/v1/warehouse/pack` | Confirm packing |  |
| GET | `/api/v1/warehouse/carriers` | Carrier list |  |
## Finance

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/finance/accounts` | Chart of accounts |  |
| GET | `/api/v1/finance/journal` | Journal entries |  |
| POST | `/api/v1/finance/journal` | Post a balanced journal entry |  |
| GET | `/api/v1/finance/ap` | Accounts payable aging |  |
| GET | `/api/v1/finance/ar` | Accounts receivable aging |  |
| GET | `/api/v1/finance/invoices` | List invoices |  |
| POST | `/api/v1/finance/invoices` | Create an invoice (idempotency-key supported) | Idempotency-Key supported |
| POST | `/api/v1/finance/payments` | Record a payment |  |
| GET | `/api/v1/finance/variance` | Cost and budget variance |  |
## HR

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/employees` | List employees |  |
| POST | `/api/v1/employees` | Create an employee |  |
| GET | `/api/v1/departments` | List departments |  |
| GET | `/api/v1/hr/shifts` | Shift patterns and assignments |  |
| GET | `/api/v1/hr/attendance` | Attendance records |  |
| POST | `/api/v1/hr/attendance` | Record attendance |  |
| GET | `/api/v1/hr/skills` | Skills matrix |  |
## Maintenance

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/assets` | List assets |  |
| POST | `/api/v1/assets` | Register an asset |  |
| GET | `/api/v1/maintenance/schedules` | Preventive maintenance schedules |  |
| POST | `/api/v1/maintenance/schedules` | Create a schedule |  |
| GET | `/api/v1/maintenance/requests` | Maintenance requests |  |
| POST | `/api/v1/maintenance/requests` | Raise a request |  |
| GET | `/api/v1/maintenance/spares` | Spare parts availability |  |
## Engineering

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/ecrs` | Engineering change requests |  |
| POST | `/api/v1/ecrs` | Raise an ECR |  |
| GET | `/api/v1/ecos` | Engineering change orders |  |
| POST | `/api/v1/ecos` | Create an ECO |  |
| GET | `/api/v1/documents` | Controlled documents |  |
## CRM

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/leads` | List leads |  |
| POST | `/api/v1/leads` | Create a lead |  |
| GET | `/api/v1/opportunities` | List opportunities |  |
| POST | `/api/v1/opportunities` | Create an opportunity |  |
| GET | `/api/v1/activities` | List activities |  |
| POST | `/api/v1/activities` | Log an activity |  |
## Reports

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/reports` | Report catalogue |  |
| POST | `/api/v1/reports/run` | Run a report with parameters |  |
| GET | `/api/v1/reports/export/{id}.csv` | Download a report run as CSV (text/csv) | Returns text/csv |
## Admin

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/users` | List users |  |
| GET | `/api/v1/roles` | List roles and permissions |  |
| GET | `/api/v1/audit-log` | Audit log entries |  |
| GET | `/api/v1/settings` | Current settings |  |
| PUT | `/api/v1/settings` | Update settings |  |
| GET | `/api/v1/plants` | Plants |  |
## Integrations

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/webhooks` | List webhooks |  |
| POST | `/api/v1/webhooks` | Register a webhook |  |
| POST | `/api/v1/import/{entity}` | Import an entity from CSV with validation |  |
| GET | `/api/v1/export/{entity}.csv` | Export an entity as CSV (text/csv) | Returns text/csv |
## Search, notifications, approvals

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/search` | Global search; query parameter q |  |
| GET | `/api/v1/notifications` | Notifications for the current user |  |
| POST | `/api/v1/notifications/{id}/read` | Mark a notification read |  |
| GET | `/api/v1/approvals` | Pending and decided approvals |  |
| POST | `/api/v1/approvals/{id}/decide` | Approve or reject with reason |  |
## Reference

| Method | Route | Purpose | Notes |
|---|---|---|---|
| GET | `/api/v1/reference/uom` | Units of measure |  |
| GET | `/api/v1/reference/currencies` | Currencies |  |
| GET | `/api/v1/reference/tax-codes` | Tax codes |  |

## Route count

<!-- METRICS: coordinator confirms implemented route count against this reference. -->
