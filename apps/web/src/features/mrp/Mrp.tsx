/**
 * MRP run: net requirements and shortages from open demand.
 */
import { useMemo, useState } from 'react';
import { useStore } from '../../store';
import { DataTable, GlassCard, KpiCard, PageHeader } from '../../components/ui';
import { fmtNumber } from '../../lib/format';
import { sum } from '../../lib/math';
import { mrpPlan } from '../../lib/mrp';
import { col, num } from '../shared';
import { apiPost } from '../../services';

export function Mrp() {
  const { data, notify } = useStore();
  const [ran, setRan] = useState(false);
  const demand = useMemo(() => {
    const m: Record<string, number> = {};
    data.salesOrders
      .filter((s) => s.status !== 'Cancelled')
      .forEach((s) => {
        const bom = data.boms.find((b) => b.parentSku === s.itemSku);
        (bom?.lines || []).forEach(
          (l: any) => (m[l.itemSku] = (m[l.itemSku] || 0) + l.qty * Math.max(0, s.qty - s.shipped)),
        );
        m[s.itemSku] = (m[s.itemSku] || 0) + Math.max(0, s.qty - s.shipped);
      });
    data.workOrders
      .filter((w) => w.status !== 'Completed')
      .forEach((w) => (m[w.itemSku] = (m[w.itemSku] || 0) + Math.max(0, w.qty - w.completed)));
    return m;
  }, [data]);
  const scheduled = useMemo(() => {
    const m: Record<string, number> = {};
    data.purchaseOrders
      .filter((p) => p.status !== 'Received')
      .forEach((p) => (m[p.itemSku] = (m[p.itemSku] || 0) + Math.max(0, p.qty - p.received)));
    return m;
  }, [data]);
  const plan = mrpPlan(data.items, demand, scheduled);
  const shortages = plan.filter((p) => p.net > 0);
  return (
    <div className="view">
      <PageHeader
        title="MRP"
        subtitle="Net requirements = gross + safety stock − available − scheduled receipts (computed live from demo orders)."
        action={
          <button
            className="btn primary"
            onClick={async () => {
              setRan(true);
              const r = await apiPost('/mrp/run', {});
              notify(r.demo ? 'MRP run computed locally (API offline)' : 'MRP run posted to API');
            }}
          >
            Run MRP
          </button>
        }
      />
      <div className="kpi-grid">
        <KpiCard label="Demand lines" value={String(plan.length)} />
        <KpiCard label="Shortages" value={String(shortages.length)} />
        <KpiCard label="Planned order qty" value={fmtNumber(sum(shortages.map((s) => s.net)))} />
        <KpiCard label="Last run" value={ran ? 'Just now (demo)' : 'On load'} />
      </div>
      <GlassCard title="Planned orders / shortages">
        <DataTable
          rows={plan.map((p, i) => ({ id: String(i), ...p }))}
          cols={[
            col('itemSku', 'Item'),
            col('description', 'Description'),
            col('gross', 'Gross', num),
            col('onHand', 'On hand', num),
            col('allocated', 'Allocated', num),
            col('scheduledReceipts', 'Scheduled', num),
            col('safetyStock', 'Safety', num),
            col('net', 'Net req.', num),
            col('leadTimeDays', 'Lead days', num),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </div>
  );
}
