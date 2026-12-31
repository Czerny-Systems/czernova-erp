/**
 * Shared geometry and series helpers for the SVG chart components.
 */

/** One labeled data point in a chart series. */
export interface Pt {
  label: string;
  value: number;
}

/** viewBox geometry shared by the cartesian charts. */
export const CHART_WIDTH = 560;
export const CHART_HEIGHT = 220;
export const CHART_PADDING = 34;

/** Series palette, cycled when a chart has more slices than colors. */
export const CHART_COLORS = [
  '#7dd3fc',
  '#a78bfa',
  '#34d399',
  '#fbbf24',
  '#f87171',
  '#f472b6',
  '#94a3b8',
];

/** Largest value in a series, floored at 1 so scales never divide by zero. */
export function maxOf(data: Pt[]): number {
  return Math.max(1, ...data.map((x) => x.value));
}

/** X coordinate of point i in a series of length n. */
export function pointX(i: number, n: number): number {
  return CHART_PADDING + (i * (CHART_WIDTH - 2 * CHART_PADDING)) / Math.max(1, n - 1);
}

/** Y coordinate of a value scaled against the series maximum. */
export function pointY(value: number, max: number): number {
  return CHART_HEIGHT - CHART_PADDING - (value / max) * (CHART_HEIGHT - 2 * CHART_PADDING);
}

/** SVG polyline points string for a line series. */
export function linePoints(data: Pt[]): string {
  const max = maxOf(data);
  return data.map((d, i) => `${pointX(i, data.length)},${pointY(d.value, max)}`).join(' ');
}

export interface DonutSegment extends Pt {
  /** Share of the total, 0..1. */
  fraction: number;
  /** Cumulative fraction before this segment, 0..1 (for stroke offset). */
  startFraction: number;
  color: string;
}

/** Split a series into donut segments with fractions, offsets and colors. */
export function donutSegments(data: Pt[]): { total: number; segments: DonutSegment[] } {
  const total = data.reduce((s, d) => s + d.value, 0) || 1;
  let acc = 0;
  const segments = data.map((d, i) => {
    const fraction = d.value / total;
    const segment: DonutSegment = {
      ...d,
      fraction,
      startFraction: acc,
      color: CHART_COLORS[i % CHART_COLORS.length],
    };
    acc += fraction;
    return segment;
  });
  return { total, segments };
}
