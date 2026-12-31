/**
 * SVG donut chart with a legend; segment math lives in chartUtils.
 */

import { donutSegments, type Pt } from './chartUtils';

const RADIUS = 78;
const CIRCUMFERENCE = 2 * Math.PI * RADIUS;

export function DonutChart({ data }: { data: Pt[] }) {
  const { total, segments } = donutSegments(data);
  return (
    <div className="donut-wrap">
      <svg viewBox="0 0 200 200" className="donut" role="img" aria-label="Donut chart">
        {segments.map((d, i) => (
          <circle
            key={i}
            cx="100"
            cy="100"
            r={RADIUS}
            fill="none"
            stroke={d.color}
            strokeWidth="26"
            strokeDasharray={`${d.fraction * CIRCUMFERENCE} ${CIRCUMFERENCE}`}
            strokeDashoffset={-d.startFraction * CIRCUMFERENCE}
            transform="rotate(-90 100 100)"
          >
            <title>
              {d.label}: {d.value}
            </title>
          </circle>
        ))}
        <text x="100" y="106" textAnchor="middle" className="donut-total">
          {total}
        </text>
      </svg>
      <ul className="legend">
        {segments.map((d, i) => (
          <li key={i}>
            <span style={{ background: d.color }} /> {d.label} — {d.value}
          </li>
        ))}
      </ul>
    </div>
  );
}
