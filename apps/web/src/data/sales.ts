/**
 * Sales seed: sales orders, quotes, shipments and warehouse pick lists.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { customers } from './customers';
import { finishedGoods, items } from './items';
import { employees } from './people';

export const salesOrders: Row[] = Array.from({ length: 15 }, (_, i) => {
  const f = finishedGoods[i % finishedGoods.length];
  const qty = 2 + ((i * 3) % 18);
  const status = ['Open', 'Approved', 'Shipped', 'Open', 'Invoiced'][i % 5];
  return {
    id: `so-${i + 1}`,
    code: `SO-${9000 + i}`,
    customer: customers[i % 14].name,
    itemSku: f.sku,
    qty,
    shipped: status === 'Shipped' || status === 'Invoiced' ? qty : 0,
    price: f.price,
    total: qty * f.price,
    status,
    due: demoDate(12, 6 + (i % 23)),
  };
});

export const quotes: Row[] = salesOrders.slice(0, 10).map((s, i) => ({
  id: `q-${i + 1}`,
  code: `QT-${800 + i}`,
  customer: s.customer,
  itemSku: s.itemSku,
  qty: s.qty,
  price: s.price,
  total: s.total,
  status: ['Draft', 'Sent', 'Accepted', 'Expired'][i % 4],
  validUntil: demoDate(12, 20 + i),
}));

export const shipments: Row[] = salesOrders
  .filter((s) => s.shipped > 0)
  .concat(salesOrders.slice(0, 4))
  .map((s, i) => ({
    id: `sh-${i + 1}`,
    code: `SH-${1100 + i}`,
    salesOrder: s.code,
    customer: s.customer,
    carrier: ['Granite Freight', 'Merrimack LTL', 'Customer pickup'][i % 3],
    tracking: `TRK26${4400 + i}`,
    status: ['Shipped', 'In Transit', 'Delivered', 'Packed'][i % 4],
    shipDate: demoDate(12, 3 + i * 2),
    weightLb: 180 + i * 95,
  }));

export const pickLists: Row[] = salesOrders.slice(0, 12).map((s, i) => ({
  id: `pk-${i + 1}`,
  code: `PK-${1200 + i}`,
  salesOrder: s.code,
  itemSku: s.itemSku,
  qty: s.qty,
  picked: i % 3 === 0 ? s.qty : Math.floor(s.qty / 2),
  location: items.find((x) => x.sku === s.itemSku)?.location || 'A-01',
  status: ['Open', 'Picking', 'Picked'][i % 3],
  assignee: employees[(i * 5) % 24].name,
}));
