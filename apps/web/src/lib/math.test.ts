/**
 * Math helpers, ids and grouping utilities.
 */
import { describe, expect, it } from 'vitest';
import { nextCode, uid } from './ids';
import { avg, clamp, pct, sum } from './math';

describe('misc utils', () => {
  it('sum/avg/clamp/pct', () => {
    expect(sum([1, 2, 3])).toBe(6);
    expect(avg([])).toBe(0);
    expect(clamp(5, 0, 3)).toBe(3);
    expect(pct(1, 0)).toBe(0);
  });
  it('uid unique-ish', () => expect(uid()).not.toBe(uid()));
  it('nextCode', () => expect(nextCode('WO', [{}, {}] as any)).toBe('WO-0003'));
});
