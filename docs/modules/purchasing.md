# Purchasing and Suppliers - Czernova ERP Module Guide

## Purpose

Suppliers, scorecards, requests for quotation, purchase orders, and receiving.

## Screens

Suppliers, purchasing, receiving. All screens share the grouped sidebar, top-bar search, notifications, and demo-data badge. Tables sort, filter, and paginate; status is always text plus colour, never colour alone.

## Primary workflows

Maintain suppliers; issue an RFQ; raise and approve a purchase order; receive against it and inspect scorecard performance.

Work through a workflow in order and finish the record you start: half-completed documents (a receipt without a location, an NCR without disposition, a journal that does not balance) are where ERP data goes to die. The API validates transitions, so an impossible step returns a problem-details error explaining why, instead of silently succeeding.

## Core records

Supplier, RFQ, purchase order, receipt.

## Status language

Draft, sent, approved, partially received, received, closed, cancelled. Status changes are validated server-side. If a transition is refused, read the error detail; it names the rule, for example receiving beyond tolerance or closing a record with open children.

## Validation and honesty rules

- Quantities, money, and dates are validated on the server; the form checks are a courtesy, not the rule.
- Stock and money movements require a reason where the workflow asks for one, and write audit entries.
- Demo data is fictional. If the demo badge is showing, you are looking at seeded Apex Fabrication Works data, not a live plant.
- A success toast means the server confirmed. No confirmation, no green.

## API routes

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/v1/suppliers` | List suppliers |
| POST | `/api/v1/suppliers` | Create a supplier |
| GET | `/api/v1/suppliers/{id}/scorecard` | Supplier delivery and quality scorecard |
| GET | `/api/v1/rfqs` | List requests for quotation |
| POST | `/api/v1/rfqs` | Create an RFQ |
| GET | `/api/v1/purchase-orders` | List purchase orders |
| POST | `/api/v1/purchase-orders` | Create a purchase order (idempotency-key supported) |
| POST | `/api/v1/purchase-orders/{id}/receive` | Receive goods against a purchase order |

Full conventions (idempotency, problem details, pagination) are in [../api-reference.md](../api-reference.md).

## Troubleshooting

| Symptom | Likely cause | Action |
|---|---|---|
| Demo badge visible | API unreachable | Check `GET /api/v1/health`, `VITE_API_BASE`, and that the API is running on 5080 |
| Save refused with field errors | Server validation | Fix the named fields; do not retry unchanged |
| Record missing from list | Filter, plant scope, or status | Clear filters and check plant and status before assuming data loss |
| Totals look wrong | Stale view or wrong period | Refresh, check date range and plant, then trace to source records |
