# RBAC Guide - Czernova ERP

Roles grant module actions: view, create, edit, approve, post, administer. Enforcement is server-side; hiding a button is not authorization. Demo mode runs without real credentials and is labelled; production requires real authentication.

## Suggested roles

| Role | Typical access |
|---|---|
| Operator | Shop floor clock, consumption, scrap; view work orders |
| Planner | MRP, work orders, capacity, inventory view |
| Buyer | Suppliers, RFQs, purchase orders, receiving |
| Sales | Customers, quotes, sales orders, shipments view |
| Quality | Inspections, NCR, CAPA, SPC, certificates |
| Warehouse | Pick lists, pick, pack, shipments |
| Finance | Journal, AP, AR, invoices, payments, variance |
| HR | Employees, shifts, attendance, skills |
| Maintenance | Assets, schedules, requests, spares |
| Engineer | BOM revisions, ECR/ECO, documents |
| Admin | Users, roles, settings, plants, audit review |

Least privilege by default. Approvals record decider, decision, and reason. Review the audit log after role changes.
