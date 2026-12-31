/**
 * Pure table operations behind DataTable: filter, sort, paginate, group.
 */

import { clamp, round2 } from './math';
import type { Row } from './types';

/** Case-insensitive substring filter across every value in a row. */

export function filterRows(rows: Row[], q: string) {
  const s = q.trim().toLowerCase();
  if (!s) return rows;
  return rows.filter((r) =>
    Object.values(r).some((v) =>
      String(v ?? '')
        .toLowerCase()
        .includes(s),
    ),
  );
}

/** Sort rows by a key; numeric when both values are numbers, else lexical. */

export function sortRows(rows: Row[], key: string, dir: 1 | -1) {
  return [...rows].sort((a, b) => {
    const x = a[key],
      y = b[key];
    if (typeof x === 'number' && typeof y === 'number') return (x - y) * dir;
    return String(x ?? '').localeCompare(String(y ?? '')) * dir;
  });
}

/** Slice one page of rows, clamping the page into range. */

export function paginate<T>(rows: T[], page: number, size: number) {
  const total = rows.length;
  const pages = Math.max(1, Math.ceil(total / size));
  const p = clamp(page, 1, pages);
  return { items: rows.slice((p - 1) * size, p * size), total, pages, page: p };
}

/** Sum a value column grouped by a label column, largest first. */

export function groupSum(rows: Row[], key: string, valueKey: string) {
  const m = new Map<string, number>();
  rows.forEach((r) =>
    m.set(String(r[key] ?? '—'), (m.get(String(r[key] ?? '—')) || 0) + (Number(r[valueKey]) || 0)),
  );
  return [...m.entries()]
    .map(([label, value]) => ({ label, value: round2(value) }))
    .sort((a, b) => b.value - a.value);
}

/** Count rows grouped by a label column, largest first. */

export function groupCount(rows: Row[], key: string) {
  const m = new Map<string, number>();
  rows.forEach((r) => m.set(String(r[key] ?? '—'), (m.get(String(r[key] ?? '—')) || 0) + 1));
  return [...m.entries()]
    .map(([label, value]) => ({ label, value }))
    .sort((a, b) => b.value - a.value);
}
