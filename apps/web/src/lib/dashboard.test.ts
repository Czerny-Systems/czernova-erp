/**
 * Dashboard KPIs computed from seed.
 */
import { describe, expect, it } from 'vitest';
import { dashboardKpis } from './dashboard';
import { round2, sum } from './math';
import { demoData } from '../data';

describe('dashboard kpis computed', () => {
  const k = dashboardKpis(demoData);
  it('inventory value positive', () => expect(k.inventoryValue).toBeGreaterThan(0));
  it('open WO <= total', () =>
    expect(k.openWorkOrders).toBeLessThanOrEqual(demoData.workOrders.length));
  it('oee in range', () => {
    expect(k.oeePct).toBeGreaterThan(0);
    expect(k.oeePct).toBeLessThanOrEqual(100);
  });
  it('quality pass in range', () => {
    expect(k.qualityPassPct).toBeGreaterThan(50);
    expect(k.qualityPassPct).toBeLessThanOrEqual(100);
  });
  it('ar outstanding matches invoices', () =>
    expect(k.arOutstanding).toBe(round2(sum(demoData.invoices.map((i) => i.amount - i.paid)))));
  it('empty data safe', () => {
    const e = dashboardKpis({});
    expect(e.inventoryValue).toBe(0);
    expect(e.oeePct).toBe(0);
  });
});
