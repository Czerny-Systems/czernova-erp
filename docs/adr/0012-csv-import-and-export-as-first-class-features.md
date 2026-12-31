# ADR 0012: CSV import and export as first-class features

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Operators live in spreadsheets; data ownership must be practical.

## Decision

Per-entity CSV export, validated import with row-level errors, report CSV download.

## Consequences

Migration and analysis without vendor lock-in; imports treated as untrusted input.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
