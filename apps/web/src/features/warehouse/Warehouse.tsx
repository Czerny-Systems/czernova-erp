/**
 * Warehouse picking, packing and carriers.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { col, num } from '../shared';

export function Warehouse() {
  const { data, update } = useStore();
  return (
    <div className="view">
      <PageHeader title="Warehouse" subtitle="Pick, pack and carriers." />
      <GlassCard title="Pick lists">
        <DataTable
          rows={data.pickLists}
          cols={[
            col('code', 'Code'),
            col('salesOrder', 'SO'),
            col('itemSku', 'Item'),
            col('qty', 'Qty', num),
            col('picked', 'Picked', num),
            col('location', 'Location'),
            col('status', 'Status'),
            col('assignee', 'Assignee'),
          ]}
          actions={(r) => (
            <button
              className="btn small"
              onClick={() => update('pickLists', r.id, { picked: r.qty, status: 'Picked' })}
            >
              Pick all
            </button>
          )}
        />
      </GlassCard>
      <GlassCard title="Carriers">
        <DataTable
          rows={[
            { id: '1', name: 'Granite Freight', service: 'LTL', status: 'Active' },
            { id: '2', name: 'Merrimack LTL', service: 'Regional', status: 'Active' },
            { id: '3', name: 'Customer pickup', service: 'Will-call', status: 'Active' },
          ]}
          cols={[col('name', 'Carrier'), col('service', 'Service'), col('status', 'Status')]}
        />
      </GlassCard>
    </div>
  );
}
