/**
 * Maps free-text record statuses to a visual tone for StatusPill.
 */

export type StatusTone = 'good' | 'bad' | 'warn' | 'info';

const GOOD =
  /pass|active|completed|shipped|paid|approved|running|available|released|covered|done|delivered|won|implemented|verified/i;
const BAD = /fail|overdue|critical|down|hold|quarantine|shortage|rejected|lost|expired/i;
const WARN = /pending|open|planned|draft|watch|conditional|maintenance|scheduled|new/i;

/** Classify a status label into a pill tone; unknown labels are informational. */
export function statusTone(value: unknown): StatusTone {
  const s = String(value ?? '—');
  if (GOOD.test(s)) return 'good';
  if (BAD.test(s)) return 'bad';
  if (WARN.test(s)) return 'warn';
  return 'info';
}

/** Column keys whose cells render as status pills in DataTable. */
export function isStatusColumn(key: string): boolean {
  return /status|result|severity|priority|stage|aging/i.test(key);
}
