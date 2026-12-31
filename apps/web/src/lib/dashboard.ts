/**
 * Dashboard KPI aggregation computed from the current dataset.
 */

import { weightedPipeline } from './crm';
import { inventoryValue, lowStock } from './inventory';
import { avg, pct, round2, sum } from './math';
import type { Row } from './types';

/** Headline KPIs for the dashboard, all computed from the live dataset. */

export function dashboardKpis(d: Record<string, Row[]>) {
  const items = d.items || [];
  const wo = d.workOrders || [];
  const po = d.purchaseOrders || [];
  const so = d.salesOrders || [];
  const insp = d.inspections || [];
  const oeeRows = d.oee || [];
  return {
    inventoryValue: inventoryValue(items),
    openWorkOrders: wo.filter((x) => !['Completed', 'Cancelled'].includes(x.status)).length,
    openPurchaseOrders: po.filter((x) => !['Received', 'Cancelled'].includes(x.status)).length,
    openSalesOrders: so.filter((x) => !['Shipped', 'Cancelled', 'Invoiced'].includes(x.status))
      .length,
    lowStockCount: lowStock(items).length,
    qualityPassPct: round2(pct(insp.filter((x) => x.result === 'Pass').length, insp.length)),
    oeePct: round2(avg(oeeRows.map((x) => x.oee))),
    arOutstanding: round2(sum((d.invoices || []).map((x) => (x.amount || 0) - (x.paid || 0)))),
    apOutstanding: round2(sum((d.ap || []).map((x) => (x.amount || 0) - (x.paid || 0)))),
    onTimePct: round2(
      pct(
        so.filter((x) => x.status === 'Shipped').length,
        Math.max(1, so.filter((x) => ['Shipped', 'Overdue'].includes(x.status)).length),
      ),
    ),
    revenueOpen: round2(sum(so.filter((x) => x.status !== 'Cancelled').map((x) => x.total || 0))),
    pipeline: weightedPipeline(d.opportunities || []),
  };
}
