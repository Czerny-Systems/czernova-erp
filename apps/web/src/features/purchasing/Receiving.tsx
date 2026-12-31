/**
 * Receive goods against open purchase orders.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { col, date, num } from '../shared';

export function Receiving() {
  const { data, update, notify } = useStore();
  const open = data.purchaseOrders.filter((p) => p.received < p.qty);
  return (
    <div className="view">
      <PageHeader title="Receiving" subtitle="Receive against open purchase orders (demo store)." />
      <GlassCard>
        <DataTable
          rows={open}
          cols={[
            col('code', 'PO'),
            col('supplier', 'Supplier'),
            col('itemSku', 'Item'),
            col('qty', 'Ordered', num),
            col('received', 'Received', num),
            col('status', 'Status'),
            col('due', 'Due', date),
          ]}
          actions={(r) => (
            <button
              className="btn small primary"
              onClick={() => {
                update('purchaseOrders', r.id, { received: r.qty, status: 'Received' });
                notify(`${r.code} fully received (demo)`);
              }}
            >
              Receive all
            </button>
          )}
        />
      </GlassCard>
    </div>
  );
}
