/**
 * Colored pill for record statuses; tone comes from lib/status.
 */

import { statusTone } from '../../lib/status';

export function StatusPill({ value }: { value: unknown }) {
  const label = String(value ?? '—');
  return <span className={`pill ${statusTone(value)}`}>{label}</span>;
}
