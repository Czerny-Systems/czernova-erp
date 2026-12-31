# ADR 0005: RFC 9457 problem details

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Clients need machine-readable, field-level errors.

## Decision

Every API error is problem details with correlation id and field errors where relevant.

## Consequences

Consistent error UI; no stack traces to clients.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
