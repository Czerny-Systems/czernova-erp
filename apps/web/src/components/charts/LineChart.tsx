/**
 * SVG line chart with point markers and category labels.
 */

import {
  CHART_HEIGHT,
  CHART_WIDTH,
  linePoints,
  maxOf,
  pointX,
  pointY,
  type Pt,
} from './chartUtils';

export function LineChart({ data, color = '#7dd3fc' }: { data: Pt[]; color?: string }) {
  const max = maxOf(data);
  return (
    <svg
      viewBox={`0 0 ${CHART_WIDTH} ${CHART_HEIGHT}`}
      className="chart"
      role="img"
      aria-label="Line chart"
    >
      <polyline points={linePoints(data)} fill="none" stroke={color} strokeWidth="3" />
      {data.map((d, i) => (
        <g key={i}>
          <circle cx={pointX(i, data.length)} cy={pointY(d.value, max)} r="4" fill={color} />
          <text
            x={pointX(i, data.length)}
            y={CHART_HEIGHT - 8}
            textAnchor="middle"
            className="chart-label"
          >
            {d.label}
          </text>
        </g>
      ))}
    </svg>
  );
}
