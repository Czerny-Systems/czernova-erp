# ADR 0001: React, Vite, and TypeScript frontend

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

A dense ERP console needs fast iteration, strong typing against API contracts, and a mature component ecosystem.

## Decision

React 18 with Vite 5 and TypeScript in `apps/web`.

## Consequences

Typed views and shared contracts; build-time env configuration; SPA served by nginx in Docker.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
