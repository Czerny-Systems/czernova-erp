/**
 * Sales computations: available-to-promise, order totals and margin.
 */

import { available } from './inventory';
import { pct, round2 } from './math';
import type { Row } from './types';

/** Available-to-promise: available stock plus scheduled receipts, less commitments. */

export function atp(item: Row, scheduledReceipts = 0, committed = 0) {
  return Math.max(0, available(item) + scheduledReceipts - committed);
}

/** Whether a quantity can be promised from current ATP. */

export function canPromise(item: Row, qty: number, scheduled = 0, committed = 0) {
  return atp(item, scheduled, committed) >= qty;
}

/** Line total for quantity x price less an optional discount percent. */

export function orderTotal(qty: number, price: number, discountPct = 0) {
  return round2(qty * price * (1 - discountPct / 100));
}

/** Gross margin percent of price over cost. */

export function marginPct(price: number, cost: number) {
  return price ? round2(pct(price - cost, price)) : 0;
}
