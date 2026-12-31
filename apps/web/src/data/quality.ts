/**
 * Quality seed: inspections, NCRs, CAPAs and the SPC measurement series.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { items } from './items';
import { employees } from './people';

export const inspections: Row[] = Array.from({ length: 18 }, (_, i) => ({
  id: `insp-${i + 1}`,
  code: `INS-${400 + i}`,
  itemSku: items[(i * 2) % 40].sku,
  type: ['Receiving', 'In-process', 'Final', 'First article'][i % 4],
  sample: 20 + (i % 5) * 10,
  defects: i % 7 === 0 ? 3 : i % 3,
  result: i % 7 === 0 ? 'Fail' : i % 5 === 0 ? 'Conditional' : 'Pass',
  inspector: employees[(i * 3) % 24].name,
  date: demoDate(12, 2 + (i % 27)),
}));

export const ncrs: Row[] = Array.from({ length: 8 }, (_, i) => ({
  id: `ncr-${i + 1}`,
  code: `NCR-${210 + i}`,
  itemSku: items[(i * 4) % 40].sku,
  severity: ['Minor', 'Major', 'Minor', 'Critical'][i % 4],
  description: [
    'Dimension out of tolerance',
    'Surface finish defect',
    'Missing certification',
    'Weld porosity',
  ][i % 4],
  status: ['Open', 'InProgress', 'Closed'][i % 3],
  owner: employees[(i * 2) % 24].name,
  due: demoDate(12, 15 + i),
}));

export const capas: Row[] = ncrs.map((n, i) => ({
  id: `capa-${i + 1}`,
  code: `CAPA-${310 + i}`,
  ncrCode: n.code,
  action: [
    'Retrain operator + checklist',
    'Fixture adjustment',
    'Supplier corrective action',
    'Process parameter lock',
  ][i % 4],
  status: ['Open', 'InProgress', 'Closed'][i % 3],
  owner: employees[(i * 3) % 24].name,
  due: demoDate(12, 18 + i),
  effectiveness: i % 3 === 2 ? 'Verified' : 'Pending',
}));

export const spcValues = [
  40.02, 39.98, 40.05, 40.01, 39.97, 40.03, 40.06, 39.99, 40.0, 40.04, 39.96, 40.02, 40.08, 40.01,
  39.98, 40.03, 40.0, 40.05, 39.99, 40.22,
];
