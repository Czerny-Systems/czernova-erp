/**
 * Customer seed for Apex Fabrication Works (fictional).
 */
import type { Row } from '../lib/types';

const custNames = [
  'Harborline Logistics',
  'North Pier Foods',
  'Granite Packaging',
  'White Mountain Resorts',
  'Atlas Distribution',
  'Beacon Medical Devices',
  'Canal Street Brewing',
  'Everline Retail Group',
  'Foundry Nine',
  'Harborview Marine',
  'Ironbridge Construction',
  'Juniper Farms',
  'Keystone Plastics',
  'Lighthouse Paper Co',
];

export const customers: Row[] = custNames.map((name, i) => ({
  id: `cust-${i + 1}`,
  code: `CUS-${200 + i}`,
  name,
  segment: [
    'Logistics',
    'Food',
    'Packaging',
    'Hospitality',
    'Distribution',
    'Medical',
    'Beverage',
    'Retail',
    'Manufacturing',
    'Marine',
    'Construction',
    'Agriculture',
    'Plastics',
    'Paper',
  ][i],
  contact: `Ops contact ${i + 1}`,
  email: `ops${i + 1}@example.invalid`,
  creditLimit: 50000 + i * 25000,
  balance: 8200 + i * 6400,
  status: i === 12 ? 'Credit Hold' : 'Active',
}));
