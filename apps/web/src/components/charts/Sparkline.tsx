/**
 * Tiny inline trend line for KPI cards and table cells.
 */
export function Sparkline({ values }: { values: number[] }) {
  const m = Math.max(...values, 1),
    mn = Math.min(...values, 0);
  const pts = values
    .map(
      (v, i) =>
        `${(i * 100) / Math.max(1, values.length - 1)},${34 - ((v - mn) / Math.max(1, m - mn)) * 30}`,
    )
    .join(' ');
  return (
    <svg viewBox="0 0 100 36" className="spark" aria-hidden="true">
      <polyline points={pts} fill="none" stroke="#7dd3fc" strokeWidth="2.5" />
    </svg>
  );
}
