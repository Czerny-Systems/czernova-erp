/**
 * Finance seed: GL accounts, journal, payables, invoices and receivables.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { purchaseOrders } from './purchasing';
import { salesOrders } from './sales';

const glNames = [
  'Cash — operating',
  'Accounts receivable',
  'Inventory — raw',
  'Inventory — WIP',
  'Inventory — finished',
  'Prepaid expenses',
  'Equipment',
  'Accumulated depreciation',
  'Accounts payable',
  'Accrued payroll',
  'Sales tax payable',
  'Notes payable',
  'Owner equity',
  'Retained earnings',
  'Product sales',
  'Service revenue',
  'Cost of goods sold',
  'Direct labor',
  'Manufacturing overhead',
  'Scrap expense',
  'Freight out',
  'Rent',
  'Utilities',
  'Insurance',
  'Maintenance',
  'Office expense',
  'Marketing',
  'Software subscriptions',
  'Payroll taxes',
  'Interest expense',
];

export const accounts: Row[] = glNames.map((name, i) => ({
  id: `gl-${i + 1}`,
  code: String(1000 + i * 100),
  name,
  type: i < 8 ? 'Asset' : i < 12 ? 'Liability' : i < 14 ? 'Equity' : i < 16 ? 'Revenue' : 'Expense',
  balance: Math.round((i + 3) * 18400 * (i % 4 === 0 ? -1 : 1)),
  status: 'Active',
}));

export const journal: Row[] = Array.from({ length: 16 }, (_, i) => ({
  id: `je-${i + 1}`,
  code: `JE-${2000 + i}`,
  date: demoDate(12, 1 + i),
  account: accounts[i % 30].name,
  description: [
    'Material receipt accrual',
    'Labor posting',
    'Overhead absorption',
    'Customer invoice',
    'Vendor payment',
    'Depreciation',
  ][i % 6],
  debit: i % 2 ? 0 : 4200 + i * 730,
  credit: i % 2 ? 4200 + i * 730 : 0,
  status: i % 5 === 0 ? 'Draft' : 'Posted',
}));

export const ap: Row[] = purchaseOrders.slice(0, 12).map((p, i) => ({
  id: `ap-${i + 1}`,
  code: `AP-${1300 + i}`,
  party: p.supplier,
  amount: p.total,
  paid: i % 3 === 0 ? p.total : Math.round(p.total / 2),
  due: demoDate(12, 8 + i),
  status: i % 3 === 0 ? 'Paid' : i % 4 === 0 ? 'Overdue' : 'Open',
  aging: ['Current', '1-30', 'Current', '31-60'][i % 4],
}));

export const invoices: Row[] = salesOrders.slice(0, 12).map((s, i) => ({
  id: `inv-${i + 1}`,
  code: `INV-${1400 + i}`,
  customer: s.customer,
  amount: s.total,
  paid: i % 3 === 0 ? s.total : i % 3 === 1 ? Math.round(s.total / 2) : 0,
  status: i % 3 === 0 ? 'Paid' : i % 4 === 0 ? 'Overdue' : 'Open',
  issued: demoDate(11, 10 + i),
  due: demoDate(12, 10 + i),
}));

export const ar: Row[] = invoices.map((x, i) => ({
  ...x,
  id: `ar-${i + 1}`,
  party: x.customer,
  aging: ['Current', '1-30', 'Current', '31-60'][i % 4],
}));
