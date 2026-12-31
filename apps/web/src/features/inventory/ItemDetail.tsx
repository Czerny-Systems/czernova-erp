/**
 * Single-item detail: availability, ATP, where-used and stock adjustment.
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { DataTable, GlassCard, KpiCard, PageHeader } from '../../components/ui';
import { whereUsed } from '../../lib/bom';
import { fmtCurrency, fmtNumber, fmtPct } from '../../lib/format';
import { available, reorderQty } from '../../lib/inventory';
import { sum } from '../../lib/math';
import { atp, marginPct } from '../../lib/sales';
import { col, date, num } from '../shared';

export function ItemDetail({ id }: { id?: string }) {
  const { data, update, notify } = useStore();
  const item = data.items.find((i) => i.id === id) || data.items[0];
  const [adj, setAdj] = useState(0);
  if (!item)
    return (
      <div className="view">
        <PageHeader title="Item not found" />
      </div>
    );
  const usedIn = whereUsed(data.boms, item.sku);
  const demand = sum(
    data.salesOrders.filter((s) => s.itemSku === item.sku).map((s) => s.qty - s.shipped),
  );
  return (
    <div className="view">
      <PageHeader
        title={`${item.sku} — ${item.name}`}
        subtitle={`${item.type} · ${item.plant} · Location ${item.location}`}
      />
      <div className="kpi-grid">
        <KpiCard label="On hand" value={fmtNumber(item.onHand) + ' ' + item.uom} />
        <KpiCard label="Available" value={fmtNumber(available(item))} />
        <KpiCard label="ATP" value={fmtNumber(atp(item, 0, demand))} sub="after open demand" />
        <KpiCard label="Stock value" value={fmtCurrency(item.onHand * item.unitCost)} />
        <KpiCard
          label="Margin"
          value={item.price ? fmtPct(marginPct(item.price, item.unitCost)) : '—'}
        />
        <KpiCard label="Reorder qty" value={String(reorderQty(item))} />
      </div>
      <div className="grid2">
        <GlassCard title="Stock adjustment (demo)">
          <label className="field">
            <span>Adjustment qty (+/-)</span>
            <input type="number" value={adj} onChange={(e) => setAdj(Number(e.target.value))} />
          </label>
          <p>
            <button
              className="btn primary"
              onClick={() => {
                update('items', item.id, { onHand: Math.max(0, item.onHand + adj) });
                notify('Adjustment posted to demo store');
              }}
            >
              Post adjustment
            </button>
          </p>
          <p className="muted">
            Safety stock {item.safetyStock} · Reorder point {item.reorderPoint} · Lead time{' '}
            {item.leadTimeDays} days
          </p>
        </GlassCard>
        <GlassCard title="Where used">
          <DataTable
            rows={usedIn}
            cols={[
              col('code', 'BOM'),
              col('parentSku', 'Parent'),
              col('description', 'Description'),
              col('revision', 'Rev'),
            ]}
          />
        </GlassCard>
      </div>
      <GlassCard title="Lots">
        <DataTable
          rows={data.lots.filter((l) => l.itemSku === item.sku)}
          cols={[
            col('lot', 'Lot'),
            col('qty', 'Qty', num),
            col('location', 'Location'),
            col('expiry', 'Expiry', date),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </div>
  );
}
