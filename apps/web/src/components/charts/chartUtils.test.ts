/**
 * Chart geometry helpers: scales, line points and donut segments.
 */

import { describe, expect, it } from 'vitest';
import { donutSegments, linePoints, maxOf, pointX, pointY } from './chartUtils';

describe('chartUtils', () => {
  it('maxOf floors at 1', () => {
    expect(maxOf([])).toBe(1);
    expect(maxOf([{ label: 'a', value: 5 }])).toBe(5);
  });
  it('pointX spans the padded width', () => {
    expect(pointX(0, 3)).toBeLessThan(pointX(1, 3));
    expect(pointX(1, 3)).toBeLessThan(pointX(2, 3));
  });
  it('pointY inverts value (bigger value, higher on chart)', () => {
    expect(pointY(10, 10)).toBeLessThan(pointY(0, 10));
  });
  it('linePoints emits one pair per point', () => {
    const pts = linePoints([
      { label: 'a', value: 1 },
      { label: 'b', value: 2 },
    ]);
    expect(pts.split(' ')).toHaveLength(2);
  });
  it('donutSegments fractions sum to 1 with cumulative offsets', () => {
    const { total, segments } = donutSegments([
      { label: 'a', value: 1 },
      { label: 'b', value: 3 },
    ]);
    expect(total).toBe(4);
    expect(segments[0].fraction).toBeCloseTo(0.25);
    expect(segments[1].startFraction).toBeCloseTo(0.25);
    expect(segments.reduce((s, x) => s + x.fraction, 0)).toBeCloseTo(1);
  });
  it('donutSegments survives an all-zero series', () => {
    const { segments } = donutSegments([{ label: 'a', value: 0 }]);
    expect(segments[0].fraction).toBe(0);
  });
});
