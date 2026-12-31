# Deployment - Czernova ERP

Reference topology: web container (nginx serving the built console) and API container behind TLS, PostgreSQL with tested backups.

```bash
docker compose up --build
# web http://localhost:8082, api http://localhost:5080/api/v1/health
```

## Checklist

1. Build images from pinned bases; scan dependencies.
2. Set secrets via environment or secret manager; rotate anything ever shared.
3. Disable demo behaviour for production; confirm the demo badge is absent against the live API.
4. Run and review database migrations; back up before, verify restore after.
5. Terminate TLS at the reverse proxy, forward `/api/` to the API, keep the API port private where possible.
6. Verify `GET /api/v1/health`, log in, review the audit log, run one end-to-end order flow.
7. Re-read the honesty notes: not certified for regulated production, operator validation required.

Ports: frontend dev 5173, API 5080, Docker web 8082.
