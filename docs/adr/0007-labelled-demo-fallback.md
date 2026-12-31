# ADR 0007: Labelled demo fallback

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Evaluators need to see the console without a running API, without being misled.

## Decision

Frontend falls back to seeded demo data with a persistent "Demo data (API offline)" badge.

## Consequences

Honest evaluation; demo writes never claim server persistence.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
