/**
 * Availability, valuation, reorder, ABC.
 */
import { describe, expect, it } from 'vitest';
import { abcClassify, available, inventoryValue, lowStock, reorderQty } from './inventory';
import { demoData } from '../data';

describe('inventory math', () => {
  const items = [
    {
      sku: 'A',
      onHand: 100,
      allocated: 30,
      unitCost: 2,
      reorderPoint: 80,
      safetyStock: 50,
      annualUsage: 1000,
    },
    {
      sku: 'B',
      onHand: 10,
      allocated: 0,
      unitCost: 50,
      reorderPoint: 5,
      safetyStock: 5,
      annualUsage: 10,
    },
  ];
  it('available', () => expect(available(items[0])).toBe(70));
  it('available floors at 0', () => expect(available({ onHand: 1, allocated: 9 })).toBe(0));
  it('inventory value', () => expect(inventoryValue(items)).toBe(700));
  it('low stock', () => expect(lowStock(items).map((i) => i.sku)).toEqual(['A']));
  it('reorder qty', () => expect(reorderQty(items[0])).toBe(90));
  it('abc assigns A to top value', () => {
    const a = abcClassify(items);
    expect(a[0].sku).toBe('A');
    expect(a[0].abcClass).toBe('A');
  });
  it('abc cumulative ends 100', () => {
    const a = abcClassify(demoData.items);
    expect(a[a.length - 1].cumulativePct).toBeCloseTo(100, 0);
  });
  it('abc classes only ABC', () =>
    expect(new Set(abcClassify(demoData.items).map((i) => i.abcClass)).size).toBeLessThanOrEqual(
      3,
    ));
});
