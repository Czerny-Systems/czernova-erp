/**
 * Warehouse inventory seed: locations, lots and cycle counts.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { items } from './items';
import { employees } from './people';

export const locations: Row[] = Array.from({ length: 16 }, (_, i) => ({
  id: `loc-${i + 1}`,
  code: `${'ABCD'[i % 4]}-${String(Math.floor(i / 4) + 1).padStart(2, '0')}`,
  name: `Rack ${'ABCD'[i % 4]} aisle ${Math.floor(i / 4) + 1}`,
  plant: i % 4 === 3 ? 'Nashua Plant' : 'Derry Plant',
  type: ['Rack', 'Bulk', 'Quarantine', 'Staging'][i % 4],
  capacity: 1000,
  utilization: 38 + ((i * 11) % 58),
  status: 'Active',
}));

export const lots: Row[] = items.slice(0, 18).map((it, i) => ({
  id: `lot-${i + 1}`,
  itemSku: it.sku,
  lot: `LOT-26${String(1100 + i)}`,
  qty: Math.round(it.onHand / 3),
  location: it.location,
  expiry: demoDate(6 + (i % 6), 15),
  status: i === 7 ? 'Quarantine' : 'Available',
}));

export const cycleCounts: Row[] = items.slice(0, 12).map((it, i) => {
  const counted = it.onHand + ((i % 5) - 2) * 3;
  return {
    id: `cc-${i + 1}`,
    code: `CC-${300 + i}`,
    location: it.location,
    itemSku: it.sku,
    expected: it.onHand,
    counted,
    variance: counted - it.onHand,
    status: i % 3 === 0 ? 'Scheduled' : i % 3 === 1 ? 'InProgress' : 'Completed',
    assignee: employees[i % 24].name,
    due: demoDate(12, 10 + i),
  };
});
