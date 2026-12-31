/**
 * System seed: users, roles, audit log, notifications, approvals, webhooks.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { ecrs } from './engineering';
import { employees } from './people';
import { purchaseOrders } from './purchasing';
import { quotes } from './sales';

export const users: Row[] = employees.slice(0, 10).map((e, i) => ({
  id: `usr-${i + 1}`,
  code: `USR-${i + 1}`,
  name: e.name,
  email: `user${i + 1}@example.invalid`,
  role: [
    'Admin',
    'Production Manager',
    'Operator',
    'Quality',
    'Purchasing',
    'Sales',
    'Finance',
    'HR',
    'Maintenance',
    'Viewer',
  ][i],
  plant: e.plant,
  status: 'Active',
  lastLogin: demoDate(12, 29),
}));

export const roles: Row[] = [
  'Admin',
  'Production Manager',
  'Operator',
  'Quality',
  'Purchasing',
  'Sales',
  'Finance',
  'HR',
  'Maintenance',
  'Viewer',
].map((name, i) => ({
  id: `role-${i + 1}`,
  code: `ROLE-${i + 1}`,
  name,
  permissions: 40 - i * 3,
  users: 1 + (i % 4),
  status: 'Active',
}));

export const auditLog: Row[] = Array.from({ length: 14 }, (_, i) => ({
  id: `aud-${i + 1}`,
  code: `AUD-${600 + i}`,
  actor: users[i % 10].name,
  action: ['Created', 'Updated', 'Approved', 'Released', 'Received', 'Shipped'][i % 6],
  entity: ['Work order', 'Purchase order', 'Sales order', 'Item', 'Invoice'][i % 5],
  detail: `Demo audit event ${i + 1}`,
  at: `2026-12-${String(20 + (i % 9))}T${String(8 + (i % 9)).padStart(2, '0')}:15:00`,
}));

export const notifications: Row[] = [
  {
    id: 'n1',
    code: 'NTF-1',
    title: 'Low stock alert',
    detail: 'Several items are at or below reorder point.',
    severity: 'High',
    read: false,
    at: '2026-12-30T08:00:00',
  },
  {
    id: 'n2',
    code: 'NTF-2',
    title: 'Work order due soon',
    detail: 'WO-5001 is due this week.',
    severity: 'Normal',
    read: false,
    at: '2026-12-30T09:00:00',
  },
  {
    id: 'n3',
    code: 'NTF-3',
    title: 'Quality hold',
    detail: 'A lot is in quarantine pending inspection.',
    severity: 'High',
    read: false,
    at: '2026-12-29T14:00:00',
  },
  {
    id: 'n4',
    code: 'NTF-4',
    title: 'PM overdue',
    detail: 'A preventive maintenance task is overdue.',
    severity: 'Normal',
    read: true,
    at: '2026-12-28T10:00:00',
  },
];

export const approvals: Row[] = Array.from({ length: 8 }, (_, i) => ({
  id: `apr-${i + 1}`,
  code: `APR-${700 + i}`,
  type: ['Purchase order', 'Quote discount', 'Engineering change', 'Overtime'][i % 4],
  reference: [purchaseOrders[i].code, quotes[i].code, ecrs[i].code, 'OT-2026-52'][i % 4],
  amount: 2500 + i * 4200,
  requester: employees[(i * 3) % 24].name,
  status: i % 3 === 0 ? 'Approved' : 'Pending',
  due: demoDate(12, 30),
}));

export const webhooks: Row[] = [
  {
    id: 'wh1',
    code: 'WH-1',
    url: 'https://example.invalid/hooks/orders',
    events: 'sales-order.created',
    status: 'Active',
    lastDelivery: demoDate(12, 29),
  },
  {
    id: 'wh2',
    code: 'WH-2',
    url: 'https://example.invalid/hooks/shipments',
    events: 'shipment.shipped',
    status: 'Paused',
    lastDelivery: demoDate(12, 20),
  },
];
