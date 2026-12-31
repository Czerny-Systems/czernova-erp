# Performance - Czernova ERP

All figures here are **targets to verify by measurement**, not measured results. No benchmark numbers are claimed until they are measured on stated hardware with stated data volumes, and recorded with date and method.

| Surface | Target (unverified) |
|---|---|
| Dashboard first meaningful paint, local network, mid-range laptop | under 2 s |
| List interaction after data load | under 200 ms |
| MRP run over seed catalogue | under 5 s |
| Global search response | under 500 ms |

## Practices

Paginate lists, aggregate chart data server-side, index foreign keys and status columns, avoid N+1 queries, cache reference data, keep payloads DTO-shaped. Measure before optimising; record measurements in this file with hardware, data volume, and date when they exist.
