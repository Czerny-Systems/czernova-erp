/**
 * SPC control chart: measurements against mean and +/- 3 sigma limits.
 */
import { CHART_WIDTH, CHART_HEIGHT, CHART_PADDING } from './chartUtils';

export function SpcChart({
  points,
}: {
  points: { value: number; mean: number; ucl: number; lcl: number; outOfControl: boolean }[];
}) {
  if (!points.length) return null;
  const vals = points.flatMap((p) => [p.value, p.ucl, p.lcl]);
  const mn = Math.min(...vals),
    mx = Math.max(...vals);
  const y = (v: number) =>
    CHART_HEIGHT -
    CHART_PADDING -
    ((v - mn) / Math.max(0.0001, mx - mn)) * (CHART_HEIGHT - 2 * CHART_PADDING);
  const x = (i: number) =>
    CHART_PADDING + (i * (CHART_WIDTH - 2 * CHART_PADDING)) / Math.max(1, points.length - 1);
  const line = (k: 'mean' | 'ucl' | 'lcl') => points.map((p, i) => `${x(i)},${y(p[k])}`).join(' ');
  return (
    <svg
      viewBox={`0 0 ${CHART_WIDTH} ${CHART_HEIGHT}`}
      className="chart"
      role="img"
      aria-label="SPC control chart"
    >
      <polyline points={line('ucl')} stroke="#f87171" strokeDasharray="5 4" fill="none" />
      <polyline points={line('lcl')} stroke="#f87171" strokeDasharray="5 4" fill="none" />
      <polyline points={line('mean')} stroke="#94a3b8" strokeDasharray="2 3" fill="none" />
      <polyline
        points={points.map((p, i) => `${x(i)},${y(p.value)}`).join(' ')}
        stroke="#7dd3fc"
        strokeWidth="2.5"
        fill="none"
      />
      {points.map((p, i) => (
        <circle
          key={i}
          cx={x(i)}
          cy={y(p.value)}
          r={p.outOfControl ? 6 : 3.5}
          fill={p.outOfControl ? '#f87171' : '#7dd3fc'}
        >
          <title>
            {p.value}
            {p.outOfControl ? ' out of control' : ''}
          </title>
        </circle>
      ))}
      <text
        x={CHART_WIDTH - CHART_PADDING}
        y={y(points[0].ucl) - 4}
        textAnchor="end"
        className="chart-label"
      >
        UCL {points[0].ucl}
      </text>
      <text
        x={CHART_WIDTH - CHART_PADDING}
        y={y(points[0].lcl) + 12}
        textAnchor="end"
        className="chart-label"
      >
        LCL {points[0].lcl}
      </text>
    </svg>
  );
}
