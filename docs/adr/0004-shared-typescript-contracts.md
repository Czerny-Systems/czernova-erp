# ADR 0004: Shared TypeScript contracts

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

DTO drift between API and console causes silent breakage.

## Decision

`packages/shared` mirrors API DTOs; changes update both sides in one pull request.

## Consequences

Contract changes are visible in review.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
