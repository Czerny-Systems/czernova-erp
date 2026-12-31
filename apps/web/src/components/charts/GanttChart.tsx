/**
 * Gantt-style schedule bars, one row per work order.
 */
export function GanttChart({
  rows,
}: {
  rows: { label: string; start: number; end: number; status: string }[];
}) {
  const max = Math.max(30, ...rows.map((r) => r.end));
  return (
    <div className="gantt">
      {rows.map((r, i) => (
        <div className="gantt-row" key={i}>
          <span>{r.label}</span>
          <div className="gantt-track">
            <div
              className={`gantt-bar st-${r.status.toLowerCase()}`}
              style={{
                left: `${(r.start / max) * 100}%`,
                width: `${Math.max(3, ((r.end - r.start) / max) * 100)}%`,
              }}
              title={`${r.label} ${r.status}`}
            />
          </div>
          <small>{r.status}</small>
        </div>
      ))}
    </div>
  );
}
