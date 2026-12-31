# ADR 0010: Deterministic seeded demo dataset data

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Screenshots, tests, and demos must be reproducible and contain no real company data.

## Decision

Fixed seed for Apex Fabrication Works (sample), two plants, 2026 dates, varied statuses.

## Consequences

Reproducible demos; no privacy risk; figures labelled as demo data.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
