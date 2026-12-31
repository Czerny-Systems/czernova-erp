# ADR 0009: PostgreSQL as canonical store

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Transactional integrity, constraints, and reporting need a real relational store.

## Decision

PostgreSQL is the target canonical database; seed data is deterministic and fictional.

## Consequences

Migrations and backup discipline required before production claims.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
