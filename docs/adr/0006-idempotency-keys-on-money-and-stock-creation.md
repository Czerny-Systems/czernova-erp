# ADR 0006: Idempotency keys on money and stock creation

- Status: Accepted
- Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)

## Context

Retries and double-clicks must not double-post orders, shipments, or invoices.

## Decision

`Idempotency-Key` supported on sales order, purchase order, shipment, and invoice creation.

## Consequences

Safe retries; payload mismatch on a reused key is a 409.

## Alternatives considered

Alternatives were weighed against the project rules: backend defines truth, one source of truth per fact, honest states, no invented numbers, and operator validation before regulated use. Any future reversal of this decision needs a new ADR superseding this one, not a silent edit.
