/**
 * SVG bar chart with value labels above each bar.
 */
import { CHART_WIDTH, CHART_HEIGHT, CHART_PADDING, maxOf, type Pt } from './chartUtils';

export function BarChart({ data, color = '#a78bfa' }: { data: Pt[]; color?: string }) {
  const m = maxOf(data);
  const bw = (CHART_WIDTH - 2 * CHART_PADDING) / Math.max(1, data.length);
  return (
    <svg
      viewBox={`0 0 ${CHART_WIDTH} ${CHART_HEIGHT}`}
      className="chart"
      role="img"
      aria-label="Bar chart"
    >
      {data.map((d, i) => {
        const h = (d.value / m) * (CHART_HEIGHT - 2 * CHART_PADDING);
        return (
          <g key={i}>
            <rect
              x={CHART_PADDING + i * bw + 4}
              y={CHART_HEIGHT - CHART_PADDING - h}
              width={bw - 8}
              height={h}
              rx="6"
              fill={color}
              opacity=".85"
            >
              <title>
                {d.label}: {d.value}
              </title>
            </rect>
            <text
              x={CHART_PADDING + i * bw + bw / 2}
              y={CHART_HEIGHT - 8}
              textAnchor="middle"
              className="chart-label"
            >
              {d.label.slice(0, 10)}
            </text>
            <text
              x={CHART_PADDING + i * bw + bw / 2}
              y={CHART_HEIGHT - CHART_PADDING - h - 5}
              textAnchor="middle"
              className="chart-label"
            >
              {Math.round(d.value)}
            </text>
          </g>
        );
      })}
    </svg>
  );
}
