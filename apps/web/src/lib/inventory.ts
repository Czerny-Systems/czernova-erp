/**
 * Inventory computations: availability, valuation, reorder and ABC class.
 */

import { round2, sum } from './math';
import type { Row } from './types';

/** Stock available to promise: on hand minus allocated, floored at zero. */

export const available = (i: Row) => Math.max(0, (i.onHand || 0) - (i.allocated || 0));

/** Total inventory valuation at unit cost. */

export const inventoryValue = (items: Row[]) =>
  round2(sum(items.map((i) => (i.onHand || 0) * (i.unitCost || 0))));

/** Items whose available stock is at or below the reorder point. */

export const lowStock = (items: Row[]) =>
  items.filter((i) => available(i) <= (i.reorderPoint ?? i.safetyStock ?? 0));

/** Suggested reorder quantity: bring available stock to 2x reorder point. */

export function reorderQty(i: Row) {
  return Math.max(0, Math.ceil((i.reorderPoint || 0) * 2 - available(i)));
}

/** ABC classification by annual usage value (A < 70% cumulative, B < 90%, else C). */

export function abcClassify(items: Row[]): Row[] {
  const sorted = [...items].sort(
    (a, b) => (b.annualUsage || 0) * (b.unitCost || 0) - (a.annualUsage || 0) * (a.unitCost || 0),
  );
  const total = sum(sorted.map((i) => (i.annualUsage || 0) * (i.unitCost || 0))) || 1;
  let cum = 0;
  return sorted.map((i) => {
    const value = (i.annualUsage || 0) * (i.unitCost || 0);
    const before = cum / total;
    cum += value;
    const share = cum / total;
    return {
      ...i,
      annualValue: round2(value),
      cumulativePct: round2(share * 100),
      abcClass: before < 0.7 ? 'A' : before < 0.9 ? 'B' : 'C',
    };
  });
}
