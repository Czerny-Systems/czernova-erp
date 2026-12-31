/**
 * Variance, aging, margin, pipeline.
 */
import { describe, expect, it } from 'vitest';
import { weightedPipeline } from './crm';
import { agingBucket, daysBetween, variance } from './finance';
import { supplierScore } from './purchasing';
import { marginPct, orderTotal } from './sales';
import { groupCount, groupSum } from './table';

describe('finance / sales / crm', () => {
  it('order total discount', () => expect(orderTotal(10, 100, 10)).toBe(900));
  it('margin', () => expect(marginPct(200, 150)).toBe(25));
  it('margin zero price', () => expect(marginPct(0, 10)).toBe(0));
  it('variance favorable', () =>
    expect(variance(90, 100)).toEqual({ amount: -10, pct: -10, favorable: true }));
  it('variance unfavorable', () => expect(variance(110, 100).favorable).toBe(false));
  it.each([
    [-5, 'Current'],
    [0, 'Current'],
    [15, '1-30'],
    [45, '31-60'],
    [75, '61-90'],
    [120, '90+'],
  ])('aging %s', (d, s) => expect(agingBucket(d as number)).toBe(s));
  it('daysBetween', () => expect(daysBetween('2026-12-01', '2026-12-31')).toBe(30));
  it('supplier score', () => expect(supplierScore({ onTimePct: 90, qualityPct: 80 })).toBe(85));
  it('weighted pipeline', () =>
    expect(
      weightedPipeline([
        { value: 1000, probability: 50 },
        { value: 2000, probability: 25 },
      ]),
    ).toBe(1000));
  it('groupSum', () =>
    expect(
      groupSum(
        [
          { k: 'a', v: 2 },
          { k: 'a', v: 3 },
          { k: 'b', v: 1 },
        ],
        'k',
        'v',
      )[0],
    ).toEqual({ label: 'a', value: 5 }));
  it('groupCount', () => expect(groupCount([{ k: 'a' }, { k: 'a' }], 'k')[0].value).toBe(2));
});
