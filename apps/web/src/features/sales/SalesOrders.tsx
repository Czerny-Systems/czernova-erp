/**
 * Sales orders with order-book totals.
 */
import { useStore } from '../../store';
import { DataTable, EntityView, GlassCard } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { atp } from '../../lib/sales';
import { col, date, field, money, num } from '../shared';

export function SalesOrders() {
  const { data } = useStore();
  return (
    <EntityView
      title="Sales Orders"
      collection="salesOrders"
      kpis={[
        { label: 'Order book', value: fmtCurrency(sum(data.salesOrders.map((s) => s.total))) },
        {
          label: 'Open',
          value: String(data.salesOrders.filter((s) => s.status === 'Open').length),
        },
      ]}
      cols={[
        col('code', 'Code'),
        col('customer', 'Customer'),
        col('itemSku', 'Item'),
        col('qty', 'Qty', num),
        col('shipped', 'Shipped', num),
        col('price', 'Price', money),
        col('total', 'Total', money),
        col('status', 'Status'),
        col('due', 'Due', date),
      ]}
      fields={[
        field('code', 'Code'),
        field('customer', 'Customer'),
        field('itemSku', 'Item SKU'),
        field('qty', 'Qty', 'number'),
        field('shipped', 'Shipped', 'number'),
        field('price', 'Price', 'number'),
        field('total', 'Total', 'number'),
        field('status', 'Status', 'select', [
          'Draft',
          'Open',
          'Approved',
          'Shipped',
          'Invoiced',
          'Cancelled',
        ]),
        field('due', 'Due', 'date'),
      ]}
    >
      <GlassCard title="Available-to-promise (finished goods)">
        <DataTable
          rows={data.items
            .filter((i) => i.type === 'Finished')
            .map((i) => ({
              id: i.id,
              sku: i.sku,
              name: i.name,
              atp: atp(i),
              status: atp(i) > 0 ? 'Available' : 'Shortage',
            }))}
          cols={[
            col('sku', 'SKU'),
            col('name', 'Name'),
            col('atp', 'ATP', num),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </EntityView>
  );
}
