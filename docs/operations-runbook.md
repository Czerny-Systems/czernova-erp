# Operations Runbook - Czernova ERP

## Startup order

1. Database, verify connectivity and latest backup timestamp.
2. API, verify `GET /api/v1/health` returns healthy with expected version.
3. Web, open the console, confirm no demo badge against the live API, review audit log.

## Incidents

| Symptom | Check | Action |
|---|---|---|
| Demo badge unexpectedly on | API health, `VITE_API_BASE`, proxy `/api/` forwarding | Restore API; badge clears when live data answers |
| MRP run failed | Run record, demand data, correlation id in logs | Fix data or defect; rerun; planners review planned orders before conversion |
| Webhook failures | Delivery status, endpoint response codes | Pause webhook, fix receiver, replay deliberately |
| Approval stuck | Approver role, audit log | Reassign through admin; never edit the record directly |
| Stock totals disputed | Adjustment and receipt history, lot status | Trace to source records; correct with a reasoned adjustment, never silent edits |
| Journal imbalance reported | Entry lines, period locks | Reverse and repost; balanced entries only |

## Backup and recovery

Scheduled database backups, restore tested on a cadence, entity CSV exports for critical records. A backup never restored is a hope, not a backup.

## Escalation

Record correlation ids, timestamps, plant, and affected document numbers before escalating. Czerny Systems: https://www.czernysystems.com.
