/**
 * Seeded demo dataset shape and integrity.
 */
import { describe, expect, it } from 'vitest';
import { cloneDemo, demoData, spcValues } from './index';
import { PRODUCT_NAME } from '../config/product';

describe('demo seed integrity', () => {
  it('product name', () => expect(PRODUCT_NAME).toBe('Czernova ERP'));
  it.each([
    ['items', 40],
    ['suppliers', 12],
    ['customers', 14],
    ['employees', 24],
    ['workCenters', 10],
    ['workOrders', 18],
    ['purchaseOrders', 16],
    ['salesOrders', 15],
    ['boms', 6],
    ['assets', 14],
  ])('%s count', (k, n) => expect(demoData[k as string]).toHaveLength(n as number));
  it('gl ~30 accounts', () => expect(demoData.accounts.length).toBeGreaterThanOrEqual(28));
  it('all collections have ids', () => {
    for (const rows of Object.values(demoData)) for (const r of rows) expect(r.id).toBeTruthy();
  });
  it('ids unique per collection', () => {
    for (const rows of Object.values(demoData))
      expect(new Set(rows.map((r) => r.id)).size).toBe(rows.length);
  });
  it('boms multi-line', () => expect(demoData.boms.every((b) => b.lines.length >= 5)).toBe(true));
  it('clone is deep', () => {
    const c = cloneDemo();
    c.items[0].onHand = 999999;
    expect(demoData.items[0].onHand).not.toBe(999999);
  });
  it('statuses varied', () =>
    expect(new Set(demoData.workOrders.map((w) => w.status)).size).toBeGreaterThan(3));
  it('plants only demo plants', () =>
    expect(new Set(demoData.items.map((i) => i.plant))).toEqual(
      new Set(['Derry Plant', 'Nashua Plant']),
    ));
  it('uoms valid', () => {
    for (const i of demoData.items) expect(['EA', 'LB', 'FT', 'GAL', 'HR', 'BOX']).toContain(i.uom);
  });
});

describe('seed collections', () => {
  it('exposes 40+ collections', () => {
    expect(Object.keys(demoData).length).toBeGreaterThanOrEqual(40);
  });
  it('notifications include unread items for the badge', () => {
    expect(demoData.notifications.some((n) => !n.read)).toBe(true);
  });
  it('spc series has 20 measurements', () => {
    expect(spcValues).toHaveLength(20);
  });
});
