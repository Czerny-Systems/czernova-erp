/**
 * Purchasing seed: purchase orders and RFQs.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { items } from './items';
import { suppliers } from './suppliers';

export const purchaseOrders: Row[] = Array.from({ length: 16 }, (_, i) => {
  const it = items[i % 16];
  const qty = 50 + ((i * 37) % 400);
  const status = ['Open', 'Approved', 'Received', 'Open', 'Overdue'][i % 5];
  return {
    id: `po-${i + 1}`,
    code: `PO-${7000 + i}`,
    supplier: suppliers[i % 12].name,
    itemSku: it.sku,
    qty,
    received: status === 'Received' ? qty : Math.round((qty * (i % 3)) / 3),
    unitCost: it.unitCost,
    total: Math.round(qty * it.unitCost),
    status,
    due: demoDate(12, 5 + (i % 24)),
  };
});

export const rfqs: Row[] = Array.from({ length: 10 }, (_, i) => ({
  id: `rfq-${i + 1}`,
  code: `RFQ-${600 + i}`,
  supplier: suppliers[i % 12].name,
  itemSku: items[i % 16].sku,
  qty: 100 + i * 50,
  quotedPrice: Math.round(items[i % 16].unitCost * 0.94 * 100) / 100,
  status: ['Open', 'Quoted', 'Awarded', 'Open'][i % 4],
  due: demoDate(12, 12 + i),
}));
