/**
 * Display formatting for currency, numbers, percents and dates (USD, en-US).
 */

/** USD currency; whole dollars at/above $1,000, cents below. */

export const fmtCurrency = (v: number) =>
  new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD',
    maximumFractionDigits: Math.abs(v) >= 1000 || v === 0 ? 0 : 2,
    minimumFractionDigits: Math.abs(v) >= 1000 || v === 0 ? 0 : 2,
  }).format(v || 0);

/** Grouped number with at most two fraction digits. */

export const fmtNumber = (v: number) =>
  new Intl.NumberFormat('en-US', { maximumFractionDigits: 2 }).format(v || 0);

/** Percent value with one decimal, e.g. 87.4%. */

export const fmtPct = (v: number) => `${(v || 0).toFixed(1)}%`;

/** Short US date (Dec 25, 2026); unparseable input passes through. */

export const fmtDate = (v: string) => {
  const d = new Date(v);
  return isNaN(d.getTime())
    ? String(v ?? '')
    : d.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
};

/** Format a cell value by kind: currency, percent, number, date or text. */

export function formatValue(v: any, kind?: string) {
  if (v == null || v === '') return '—';
  if (kind === 'currency') return fmtCurrency(Number(v));
  if (kind === 'percent') return fmtPct(Number(v));
  if (kind === 'number') return fmtNumber(Number(v));
  if (kind === 'date') return fmtDate(String(v));
  if (typeof v === 'boolean') return v ? 'Yes' : 'No';
  return String(v);
}
