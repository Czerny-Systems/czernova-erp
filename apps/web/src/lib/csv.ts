/**
 * CSV serialization and browser download for table/report exports.
 */

import type { Row } from './types';

/** Serialize rows to CSV with every field quoted and quotes escaped. */

export function toCsv(rows: Row[], cols: { key: string; label: string }[]): string {
  const esc = (s: any) => `"${String(s ?? '').replaceAll('"', '""')}"`;
  return [
    cols.map((c) => esc(c.label)).join(','),
    ...rows.map((r) => cols.map((c) => esc(r[c.key])).join(',')),
  ].join('\n');
}

/** Trigger a browser download of CSV text under the given file name. */

export function downloadCsv(name: string, csv: string) {
  const a = document.createElement('a');
  a.href = URL.createObjectURL(new Blob([csv], { type: 'text/csv' }));
  a.download = name;
  a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 500);
}
