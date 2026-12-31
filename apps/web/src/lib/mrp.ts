/**
 * Material requirements planning: netting demand against stock and receipts.
 */

import type { Row } from './types';

/** Net requirement: gross demand plus safety stock, less available and scheduled receipts. */

export function mrpNet(
  gross: number,
  onHand: number,
  allocated: number,
  scheduled = 0,
  safety = 0,
) {
  return Math.max(0, Math.ceil(gross + safety - (onHand - allocated) - scheduled));
}

/** Net every demanded item and report shortages first. */

export function mrpPlan(
  items: Row[],
  demand: Record<string, number>,
  scheduled: Record<string, number> = {},
) {
  return items
    .filter((i) => demand[i.sku])
    .map((i) => {
      const gross = demand[i.sku];
      const net = mrpNet(gross, i.onHand, i.allocated, scheduled[i.sku] || 0, i.safetyStock || 0);
      return {
        itemSku: i.sku,
        description: i.name,
        gross,
        onHand: i.onHand,
        allocated: i.allocated,
        scheduledReceipts: scheduled[i.sku] || 0,
        safetyStock: i.safetyStock || 0,
        net,
        status: net > 0 ? 'Shortage' : 'Covered',
        leadTimeDays: i.leadTimeDays,
      };
    })
    .sort((a, b) => b.net - a.net);
}
