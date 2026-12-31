/**
 * Engineering seed: change requests, change orders and controlled documents.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { items } from './items';
import { employees } from './people';

export const ecrs: Row[] = Array.from({ length: 8 }, (_, i) => ({
  id: `ecr-${i + 1}`,
  code: `ECR-${900 + i}`,
  title: [
    'Bracket thickness increase',
    'Motor supplier change',
    'Enclosure vent redesign',
    'Label placement update',
  ][i % 4],
  itemSku: items[(i * 5) % 40].sku,
  status: ['Open', 'In Review', 'Approved', 'Rejected'][i % 4],
  requester: employees[(i * 2) % 24].name,
  priority: ['High', 'Normal', 'Normal', 'Low'][i % 4],
  date: demoDate(12, 5 + i * 2),
}));

export const ecos: Row[] = ecrs.slice(0, 6).map((e, i) => ({
  id: `eco-${i + 1}`,
  code: `ECO-${950 + i}`,
  ecrCode: e.code,
  title: e.title,
  status: ['Draft', 'Approved', 'Implemented'][i % 3],
  effective: demoDate(12, 24 + i),
  owner: employees[(i * 4) % 24].name,
}));

export const documents: Row[] = Array.from({ length: 12 }, (_, i) => ({
  id: `doc-${i + 1}`,
  code: `DOC-${100 + i}`,
  title: [
    'Work instruction — welding',
    'Quality manual excerpt',
    'Safety data sheet index',
    'Drawing package FG-3001',
    'Supplier quality agreement',
    'Calibration procedure',
  ][i % 6],
  type: ['Instruction', 'Manual', 'SDS', 'Drawing', 'Agreement', 'Procedure'][i % 6],
  revision: String.fromCharCode(65 + (i % 5)),
  status: i % 5 === 0 ? 'In Review' : 'Released',
  owner: employees[(i * 3) % 24].name,
  updated: demoDate(11, 8 + i),
}));
