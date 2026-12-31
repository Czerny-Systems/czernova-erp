/**
 * OEE, progress, scrap, SPC and Cpk.
 */
import { describe, expect, it } from 'vitest';
import { capacityLoad, oeeCalc, scrapPct, workOrderProgress } from './production';
import { cpk, spcStats } from './quality';
import { spcValues } from '../data';

describe('production / quality', () => {
  it.each([
    [100, 100, 100, 100],
    [90, 80, 95, 68.4],
    [0, 90, 90, 0],
  ])('oee %s', (a, p, q, exp) => expect(oeeCalc(a, p, q)).toBe(exp));
  it('oee clamps', () => expect(oeeCalc(150, 100, 100)).toBe(100));
  it('wo progress', () => expect(workOrderProgress({ qty: 50, completed: 25 })).toBe(50));
  it('scrap pct', () => expect(scrapPct({ completed: 90, scrap: 10 })).toBe(10));
  it('capacity load', () => expect(capacityLoad({ capacityHrs: 160, loadedHrs: 80 })).toBe(50));
  it('spc mean', () => expect(spcStats([10, 10, 10]).mean).toBe(10));
  it('spc flags outlier', () =>
    expect(spcStats(spcValues).points.some((p) => p.outOfControl)).toBe(true));
  it('spc ucl>lcl', () => {
    const s = spcStats(spcValues);
    expect(s.ucl).toBeGreaterThan(s.lcl);
  });
  it('cpk positive for capable', () =>
    expect(cpk([40, 40.01, 39.99, 40.02, 39.98], 40.15, 39.85)).toBeGreaterThan(1));
  it('cpk zero sd', () => expect(cpk([1, 1, 1], 2, 0)).toBe(0));
});
