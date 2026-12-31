/**
 * MRP netting, ATP, BOM cost rollup.
 */
import { describe, expect, it } from 'vitest';
import { bomMaterialCost, costRollup, whereUsed } from './bom';
import { mrpNet, mrpPlan } from './mrp';
import { atp, canPromise } from './sales';

describe('mrp / atp / bom', () => {
  it.each([
    [100, 40, 10, 20, 5, 55],
    [10, 100, 0, 0, 0, 0],
    [50, 50, 50, 0, 10, 60],
  ])('mrpNet %s', (g, o, a, s, ss, exp) => expect(mrpNet(g, o, a, s, ss)).toBe(exp));
  it('mrp plan shortage', () => {
    const p = mrpPlan(
      [{ sku: 'A', name: 'a', onHand: 10, allocated: 0, safetyStock: 5, leadTimeDays: 7 }],
      { A: 100 },
    );
    expect(p[0].net).toBe(95);
    expect(p[0].status).toBe('Shortage');
  });
  it('mrp plan covered', () => {
    const p = mrpPlan(
      [{ sku: 'A', name: 'a', onHand: 500, allocated: 0, safetyStock: 5, leadTimeDays: 7 }],
      { A: 100 },
    );
    expect(p[0].status).toBe('Covered');
  });
  it('atp', () => expect(atp({ onHand: 100, allocated: 20 }, 50, 30)).toBe(100));
  it('canPromise true/false', () => {
    expect(canPromise({ onHand: 10, allocated: 0 }, 5)).toBe(true);
    expect(canPromise({ onHand: 10, allocated: 0 }, 15)).toBe(false);
  });
  const bom = {
    laborCost: 100,
    overheadCost: 50,
    lines: [
      { itemSku: 'X', qty: 2, unitCost: 10, scrapPct: 10 },
      { itemSku: 'Y', qty: 1, unitCost: 5, scrapPct: 0 },
    ],
  };
  it('bom material with scrap', () => expect(bomMaterialCost(bom)).toBe(27));
  it('cost rollup total', () => expect(costRollup(bom).total).toBe(177));
  it('cost rollup pct sums ~100', () => {
    const r = costRollup(bom);
    expect(r.materialPct + r.laborPct + r.overheadPct).toBeCloseTo(100, 0);
  });
  it('where used', () => expect(whereUsed([bom as any], 'X')).toHaveLength(1));
  it('where used none', () => expect(whereUsed([bom as any], 'ZZZ')).toHaveLength(0));
});
