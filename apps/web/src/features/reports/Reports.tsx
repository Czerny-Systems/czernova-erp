/**
 * Report catalog; run a report against demo data and export CSV.
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { downloadCsv, toCsv } from '../../lib/csv';
import { col, num } from '../shared';

const reportDefs = [
  { id: 'inventory-valuation', name: 'Inventory valuation', collection: 'items' },
  { id: 'open-work-orders', name: 'Open work orders', collection: 'workOrders' },
  { id: 'purchase-orders', name: 'Purchase orders', collection: 'purchaseOrders' },
  { id: 'sales-orders', name: 'Sales orders', collection: 'salesOrders' },
  { id: 'ar-aging', name: 'AR aging', collection: 'ar' },
  { id: 'quality', name: 'Quality inspections', collection: 'inspections' },
  { id: 'employees', name: 'Employee roster', collection: 'employees' },
];

export function Reports() {
  const { data, notify } = useStore();
  const [sel, setSel] = useState(reportDefs[0]);
  const rows = data[sel.collection] || [];
  const cols = Object.keys(rows[0] || {})
    .filter((k) => k !== 'lines')
    .slice(0, 8)
    .map((k) => col(k, k));
  return (
    <div className="view">
      <PageHeader title="Reports" subtitle="Run a report against demo data and export CSV." />
      <GlassCard title="Report catalog">
        <DataTable
          rows={reportDefs.map((r) => ({
            id: r.id,
            name: r.name,
            records: (data[r.collection] || []).length,
          }))}
          cols={[col('name', 'Report'), col('records', 'Records', num)]}
          actions={(r) => (
            <button
              className="btn small primary"
              onClick={() => {
                setSel(reportDefs.find((x) => x.id === r.id)!);
                notify(`Ran ${r.name} (demo)`);
              }}
            >
              Run
            </button>
          )}
        />
      </GlassCard>
      <GlassCard
        title={sel.name}
        action={
          <button className="btn" onClick={() => downloadCsv(`${sel.id}.csv`, toCsv(rows, cols))}>
            Download CSV
          </button>
        }
      >
        <DataTable rows={rows} cols={cols} />
      </GlassCard>
    </div>
  );
}
