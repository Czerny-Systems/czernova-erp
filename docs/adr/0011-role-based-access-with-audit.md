# ADR 0011: Role-based access with audit

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Plant roles differ; approvals and stock movements need accountability.

## Decision

RBAC per module and action, server-enforced, with an append-only audit log and recorded approval decisions.

## Consequences

Least privilege; demo mode has no real credentials and says so.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
