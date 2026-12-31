# Reports - Czernova ERP Module Guide

## Purpose

Report catalogue, parameterised runs, and CSV export for analysis outside the system.

## Screens

Reports. All screens share the grouped sidebar, top-bar search, notifications, and demo-data badge. Tables sort, filter, and paginate; status is always text plus colour, never colour alone.

## Primary workflows

Pick a report; set parameters; run it; export CSV and reconcile totals back to the owning module.

Work through a workflow in order and finish the record you start: half-completed documents (a receipt without a location, an NCR without disposition, a journal that does not balance) are where ERP data goes to die. The API validates transitions, so an impossible step returns a problem-details error explaining why, instead of silently succeeding.

## Core records

Report definition, report run.

## Status language

Queued, running, complete, failed. Status changes are validated server-side. If a transition is refused, read the error detail; it names the rule, for example receiving beyond tolerance or closing a record with open children.

## Validation and honesty rules

- Quantities, money, and dates are validated on the server; the form checks are a courtesy, not the rule.
- Stock and money movements require a reason where the workflow asks for one, and write audit entries.
- Demo data is fictional. If the demo badge is showing, you are looking at seeded Apex Fabrication Works data, not a live plant.
- A success toast means the server confirmed. No confirmation, no green.

## API routes

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/v1/reports` | Report catalogue |
| POST | `/api/v1/reports/run` | Run a report with parameters |
| GET | `/api/v1/reports/export/{id}.csv` | Download a report run as CSV (text/csv) |

Full conventions (idempotency, problem details, pagination) are in [../api-reference.md](../api-reference.md).

## Troubleshooting

| Symptom | Likely cause | Action |
|---|---|---|
| Demo badge visible | API unreachable | Check `GET /api/v1/health`, `VITE_API_BASE`, and that the API is running on 5080 |
| Save refused with field errors | Server validation | Fix the named fields; do not retry unchanged |
| Record missing from list | Filter, plant scope, or status | Clear filters and check plant and status before assuming data loss |
| Totals look wrong | Stale view or wrong period | Refresh, check date range and plant, then trace to source records |
