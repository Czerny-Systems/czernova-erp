/**
 * Operations dashboard: KPIs and charts computed from the demo dataset.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, KpiCard, PageHeader } from '../../components/ui';
import { BarChart, DonutChart, LineChart } from '../../components/charts';
import { dashboardKpis } from '../../lib/dashboard';
import { fmtCurrency, fmtPct } from '../../lib/format';
import { available, lowStock } from '../../lib/inventory';
import { groupCount, groupSum } from '../../lib/table';
import { col } from '../shared';
import { DEMO_COMPANY } from '../../config/product';

export function Dashboard() {
  const { data } = useStore();
  const k = dashboardKpis(data);
  const byStatus = groupCount(data.workOrders, 'status');
  const invByType = groupSum(
    data.items.map((i) => ({ ...i, value: i.onHand * i.unitCost })),
    'type',
    'value',
  );
  const trend = data.salesOrders.map((s, i) => ({ label: `SO${i + 1}`, value: s.total }));
  return (
    <div className="view">
      <PageHeader
        title="Dashboard"
        subtitle={`${DEMO_COMPANY} (fictional demo) — every KPI computed from the demo dataset.`}
      />
      <div className="kpi-grid">
        <KpiCard
          label="Inventory value"
          value={fmtCurrency(k.inventoryValue)}
          sub={`${data.items.length} items`}
        />
        <KpiCard
          label="Open work orders"
          value={String(k.openWorkOrders)}
          sub={`${data.workOrders.length} total`}
        />
        <KpiCard label="Open POs" value={String(k.openPurchaseOrders)} />
        <KpiCard
          label="Open sales orders"
          value={String(k.openSalesOrders)}
          sub={fmtCurrency(k.revenueOpen) + ' order book'}
        />
        <KpiCard label="Avg OEE" value={fmtPct(k.oeePct)} />
        <KpiCard label="Quality pass" value={fmtPct(k.qualityPassPct)} />
        <KpiCard label="AR outstanding" value={fmtCurrency(k.arOutstanding)} />
        <KpiCard label="AP outstanding" value={fmtCurrency(k.apOutstanding)} />
        <KpiCard label="Low stock" value={String(k.lowStockCount)} sub="at/below reorder point" />
        <KpiCard label="Weighted pipeline" value={fmtCurrency(k.pipeline)} />
      </div>
      <div className="grid2">
        <GlassCard title="Sales order value (demo)">
          <LineChart data={trend} />
        </GlassCard>
        <GlassCard title="Inventory value by type">
          <DonutChart data={invByType} />
        </GlassCard>
        <GlassCard title="Work orders by status">
          <BarChart data={byStatus} />
        </GlassCard>
        <GlassCard title="Needs attention">
          <DataTable
            rows={[
              ...lowStock(data.items)
                .slice(0, 5)
                .map((i) => ({
                  id: i.id,
                  ref: i.sku,
                  detail: `${i.name} — ${available(i)} available`,
                  status: 'Low Stock',
                })),
              ...data.ncrs
                .filter((n) => n.status === 'Open')
                .slice(0, 3)
                .map((n) => ({ id: n.id, ref: n.code, detail: n.description, status: n.severity })),
            ]}
            cols={[col('ref', 'Ref'), col('detail', 'Detail'), col('status', 'Status')]}
          />
        </GlassCard>
      </div>
    </div>
  );
}
