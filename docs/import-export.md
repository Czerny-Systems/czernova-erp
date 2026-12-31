# Import and Export Guide - Czernova ERP

## Export

`GET /api/v1/export/{entity}.csv` exports an entity as CSV; `GET /api/v1/reports/export/{id}.csv` downloads a report run. Exports respect the caller's role and plant scope. Your data is yours: export is a feature, not a support ticket.

## Import

`POST /api/v1/import/{entity}` accepts CSV for an entity. Import validates before applying: unknown references, bad units, duplicate keys, and invalid statuses are reported per row, and a rejected batch applies nothing. Treat imported files as untrusted input; never import real company data into a demo instance.

## Order of operations

Reference data first (units of measure, currencies, tax codes), then master data (items, suppliers, customers, employees, accounts), then BOMs and routings, then open documents. Reconcile row counts and control totals after every batch.
