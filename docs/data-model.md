# Data Model - Czernova ERP

Core entities and relationships for Czernova ERP. Master data (items, suppliers, customers, employees, accounts, work centers, plants) changes slowly; transactional records (orders, receipts, inspections, journals) reference it by id and carry status, plant scope, and audit fields.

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

## Entity catalogue

| Entity | Module | Key fields | Notes |
|---|---|---|---|
| Plant | Admin | id, name | Demo: Derry Plant, Nashua Plant (fictional company) |
| Item | Inventory | sku, description, type, uom, cost, reorder point | Raw, WIP, finished |
| Location | Inventory | plant, code, type | Stocking, receiving, quarantine, shipping |
| Stock position | Inventory | item, location, lot, on-hand, allocated | Available = on-hand - allocated - quarantine |
| Lot | Inventory | item, lot number, status, expiry | Traceability anchor |
| BOM / BOM line | BOM | parent item, revision, component, quantity, scrap factor | Multi-level |
| Work order / operation | Production | item, quantity, due date, work center, status | Routing drives operations |
| Work center | Production | code, capacity hours, calendar | Capacity and OEE denominator |
| Inspection / NCR / CAPA | Quality | item, result, disposition, owner, due date | CAPA requires verification to close |
| Supplier / RFQ / purchase order / receipt | Purchasing | terms, lines, quantities, prices | Receiving posts stock and AP accrual |
| Customer / quote / sales order / shipment | Sales | terms, lines, promised dates, carrier | ATP guards promising |
| Pick list / package | Warehouse | order, location, lot, quantity, weight | Pick then pack then ship |
| Account / journal / invoice / payment | Finance | account type, debit, credit, due date | Journals must balance |
| Employee / department / shift / skill | HR | role, department, shift, skill level | Skills gate assignments |
| Asset / schedule / request / spare | Maintenance | asset, interval, priority, status | Spares checked before downtime |
| ECR / ECO / document | Engineering | change, impact, revision, approval | Where-used before approval |
| Lead / opportunity / activity | CRM | stage, value, next activity | Won hands to quoting |
| User / role / audit entry / approval | Admin | permissions, actor, action, reason | Append-only audit |
| Webhook / import batch | Integrations | url, events, status, row errors | Delivery status visible |

## Conventions

- Ids are opaque; document numbers are human fields.
- Money is USD in demo data, stored as decimal, never float.
- Quantities carry a unit of measure (EA, LB, FT, GAL, HR, BOX in demo data).
- Statuses come from the module vocabulary in the module guides; transitions are server-validated.
- Seed data is deterministic and fictional; see the README demo section.
