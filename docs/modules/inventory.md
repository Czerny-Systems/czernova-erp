# Inventory - Czernova ERP Module Guide

## Purpose

Item master, stock positions, adjustments, locations, lots, cycle counts, ABC classification, and reorder signals.

## Screens

Inventory, item detail, locations, lots, cycle counts. All screens share the grouped sidebar, top-bar search, notifications, and demo-data badge. Tables sort, filter, and paginate; status is always text plus colour, never colour alone.

## Primary workflows

Create or edit an item; review on-hand, allocated, and available stock; post an adjustment with a reason; count a location; act on reorder and ABC views.

Work through a workflow in order and finish the record you start: half-completed documents (a receipt without a location, an NCR without disposition, a journal that does not balance) are where ERP data goes to die. The API validates transitions, so an impossible step returns a problem-details error explaining why, instead of silently succeeding.

## Core records

Item, stock position, location, lot, adjustment, cycle count.

## Status language

Active, inactive, obsolete; lot: available, quarantine, consumed, expired. Status changes are validated server-side. If a transition is refused, read the error detail; it names the rule, for example receiving beyond tolerance or closing a record with open children.

## Validation and honesty rules

- Quantities, money, and dates are validated on the server; the form checks are a courtesy, not the rule.
- Stock and money movements require a reason where the workflow asks for one, and write audit entries.
- This is sample dataset. If the demo badge is showing, you are looking at seeded Apex Fabrication Works data, not a live plant.
- A success toast means the server confirmed. No confirmation, no green.

## API routes

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/v1/items` | List items with search and filters |
| POST | `/api/v1/items` | Create an item |
| GET | `/api/v1/items/{id}` | Get one item |
| PUT | `/api/v1/items/{id}` | Update an item |
| DELETE | `/api/v1/items/{id}` | Deactivate or delete an item |
| GET | `/api/v1/items/{id}/stock` | Stock positions for an item by plant and location |
| POST | `/api/v1/inventory/adjustments` | Post a stock adjustment with reason |
| GET | `/api/v1/inventory/locations` | List stock locations |
| GET | `/api/v1/inventory/lots` | List lots with status and expiry |
| POST | `/api/v1/inventory/cycle-counts` | Record a cycle count |
| GET | `/api/v1/inventory/abc` | ABC classification by value and movement |
| GET | `/api/v1/inventory/reorder` | Items at or below reorder point |

Full conventions (idempotency, problem details, pagination) are in [../api-reference.md](../api-reference.md).

## Troubleshooting

| Symptom | Likely cause | Action |
|---|---|---|
| Demo badge visible | API unreachable | Check `GET /api/v1/health`, `VITE_API_BASE`, and that the API is running on 5080 |
| Save refused with field errors | Server validation | Fix the named fields; do not retry unchanged |
| Record missing from list | Filter, plant scope, or status | Clear filters and check plant and status before assuming data loss |
| Totals look wrong | Stale view or wrong period | Refresh, check date range and plant, then trace to source records |
