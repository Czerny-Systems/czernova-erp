/**
 * Nav covers every module route.
 */
import { describe, expect, it } from 'vitest';
import { NAV } from './nav';

describe('navigation coverage', () => {
  const routes = NAV.flatMap((g) => g.items.map((i) => i.route));
  it('25+ views in nav', () => expect(routes.length).toBeGreaterThanOrEqual(25));
  it.each([
    'dashboard',
    'inventory',
    'bom',
    'mrp',
    'work-orders',
    'schedule',
    'capacity',
    'shopfloor',
    'oee',
    'quality',
    'ncr-capa',
    'spc',
    'suppliers',
    'purchasing',
    'receiving',
    'customers',
    'quotes',
    'sales-orders',
    'shipments',
    'warehouse',
    'finance',
    'journal',
    'ap-ar',
    'invoices',
    'employees',
    'attendance',
    'skills',
    'maintenance',
    'engineering',
    'crm',
    'reports',
    'admin',
    'audit',
    'settings',
    'notifications',
    'approvals',
    'help',
    'legal',
    'onboarding',
  ])('route %s present', (r) => expect(routes).toContain(r));
  it('routes unique', () => expect(new Set(routes).size).toBe(routes.length));
});
