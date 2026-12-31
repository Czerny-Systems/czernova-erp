/**
 * Production seed: work centers, OEE, BOMs, work orders, routings, downtime.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { finishedGoods, items } from './items';

export const workCenters: Row[] = [
  'Laser Cell',
  'Press Brake',
  'CNC Mill 1',
  'CNC Lathe',
  'Weld Bay A',
  'Weld Bay B',
  'Powder Coat',
  'Assembly 1',
  'Assembly 2',
  'Test & Pack',
].map((name, i) => ({
  id: `wc-${i + 1}`,
  code: `WC-${10 + i}`,
  name,
  plant: i > 7 ? 'Nashua Plant' : 'Derry Plant',
  capacityHrs: 160,
  loadedHrs: 96 + ((i * 23) % 78),
  efficiency: 84 + ((i * 4) % 15),
  status: i === 5 ? 'Maintenance' : 'Running',
}));

export const oee: Row[] = workCenters.map((w, i) => {
  const a = 86 + ((i * 3) % 13),
    p = 82 + ((i * 5) % 16),
    q = 94 + ((i * 2) % 6);
  return {
    id: `oee-${i + 1}`,
    workCenter: w.name,
    availability: a,
    performance: p,
    quality: q,
    oee: Math.round((a * p * q) / 100) / 100,
  };
});

export const boms: Row[] = finishedGoods.slice(0, 6).map((f, i) => ({
  id: `bom-${i + 1}`,
  code: `BOM-${f.sku}`,
  parentSku: f.sku,
  description: f.name,
  revision: String.fromCharCode(65 + i),
  status: 'Released',
  laborCost: 180 + i * 95,
  overheadCost: 120 + i * 60,
  lines: [0, 1, 2, 5, 6]
    .map((off, j) => {
      const c = items[(i * 3 + off) % 16];
      return {
        itemSku: c.sku,
        description: c.name,
        qty: [12, 4, 2, 6, 8][j],
        uom: c.uom,
        unitCost: c.unitCost,
        scrapPct: [2, 1, 0, 3, 1][j],
      };
    })
    .concat([
      {
        itemSku: items[16 + i].sku,
        description: items[16 + i].name,
        qty: 1,
        uom: 'EA',
        unitCost: items[16 + i].unitCost,
        scrapPct: 1,
      },
    ]),
}));

export const workOrders: Row[] = Array.from({ length: 18 }, (_, i) => {
  const f = finishedGoods[i % finishedGoods.length];
  const qty = 10 + ((i * 7) % 60);
  const status = ['Released', 'InProgress', 'Planned', 'InProgress', 'Completed', 'OnHold'][i % 6];
  return {
    id: `wo-${i + 1}`,
    code: `WO-${5000 + i}`,
    itemSku: f.sku,
    description: f.name,
    qty,
    completed: status === 'Completed' ? qty : Math.round(qty * [0, 0.35, 0.6, 0.85][i % 4]),
    scrap: i % 5,
    workCenter: workCenters[i % 10].name,
    status,
    priority: ['Normal', 'High', 'Normal', 'Critical', 'Low'][i % 5],
    start: demoDate(12, 1 + (i % 20)),
    due: demoDate(12, 8 + (i % 22)),
    cost: qty * f.unitCost,
  };
});

export const routings: Row[] = finishedGoods.flatMap((f, i) =>
  ['Cut', 'Form / Machine', 'Weld / Assemble', 'Finish & Test'].map((op, j) => ({
    id: `rt-${i * 4 + j + 1}`,
    code: `RT-${f.sku}-${j + 1}`,
    itemSku: f.sku,
    operation: op,
    workCenter: workCenters[(i + j) % 10].name,
    setupHrs: 0.5 + j * 0.25,
    runHrs: 1.2 + j * 0.8 + i * 0.1,
    sequence: j + 1,
  })),
);

export const downtime: Row[] = workCenters.map((w, i) => ({
  id: `dt-${i + 1}`,
  workCenter: w.name,
  reason: [
    'Tool change',
    'Material wait',
    'Planned maintenance',
    'Quality hold',
    'Setup',
    'Breakdown',
  ][i % 6],
  minutes: 25 + ((i * 17) % 110),
  date: demoDate(12, 20 + (i % 9)),
  status: i % 4 === 0 ? 'Open' : 'Closed',
}));
