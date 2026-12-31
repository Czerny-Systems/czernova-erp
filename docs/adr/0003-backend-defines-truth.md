# ADR 0003: Backend defines truth

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Totals and statuses computed in two places eventually disagree.

## Decision

All rules, totals, and transitions live in API services; the frontend renders server outcomes.

## Consequences

One rule per fact; frontend stays honest about failure.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
