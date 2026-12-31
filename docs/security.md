# Security - Czernova ERP

Zero-trust posture: authenticate every user, authorize every action server-side, validate every input, audit every significant change.

## Controls

- **Authentication and RBAC:** real credentials and server-enforced roles are required for any production deployment. Demo mode has no real credentials and is labelled. See [rbac.md](rbac.md).
- **Secrets:** environment or secret manager only; never in source, screenshots, issues, or docs. Rotate anything shared in plain text.
- **Validation:** types, ranges, references, and status transitions validated server-side; CSV import is untrusted input.
- **Idempotency:** order, PO, shipment, and invoice creation accept `Idempotency-Key` to prevent duplicate posting.
- **Audit:** stock movements, approvals, journal postings, and status changes record actor, time, and reason.
- **Transport:** TLS at the proxy, HSTS, security headers from nginx, API port not public where avoidable.
- **Errors:** problem details without stack traces or internal identifiers beyond a correlation id.
- **Dependencies:** pin and update deliberately; review advisories before release.

Report security issues privately to Czerny Systems via https://www.czernysystems.com rather than opening a public issue with exploit detail.
