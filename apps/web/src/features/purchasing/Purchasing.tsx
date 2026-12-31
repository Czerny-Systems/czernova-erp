/**
 * Purchase orders and RFQs (tabbed).
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { EntityView, Tabs } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { col, date, field, money, num } from '../shared';

export function Purchasing() {
  const [tab, setTab] = useState('Purchase Orders');
  const { data } = useStore();
  return (
    <div className="view">
      <Tabs tabs={['Purchase Orders', 'RFQs']} active={tab} onChange={setTab} />
      {tab === 'RFQs' ? (
        <EntityView
          title="RFQs"
          collection="rfqs"
          cols={[
            col('code', 'Code'),
            col('supplier', 'Supplier'),
            col('itemSku', 'Item'),
            col('qty', 'Qty', num),
            col('quotedPrice', 'Quoted', money),
            col('status', 'Status'),
            col('due', 'Due', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('supplier', 'Supplier'),
            field('itemSku', 'Item SKU'),
            field('qty', 'Qty', 'number'),
            field('quotedPrice', 'Quoted price', 'number'),
            field('status', 'Status', 'select', ['Open', 'Quoted', 'Awarded', 'Closed']),
            field('due', 'Due', 'date'),
          ]}
        />
      ) : (
        <EntityView
          title="Purchase Orders"
          collection="purchaseOrders"
          kpis={[
            {
              label: 'Open value',
              value: fmtCurrency(
                sum(data.purchaseOrders.filter((p) => p.status !== 'Received').map((p) => p.total)),
              ),
            },
            {
              label: 'Overdue',
              value: String(data.purchaseOrders.filter((p) => p.status === 'Overdue').length),
            },
          ]}
          cols={[
            col('code', 'Code'),
            col('supplier', 'Supplier'),
            col('itemSku', 'Item'),
            col('qty', 'Qty', num),
            col('received', 'Received', num),
            col('unitCost', 'Unit cost', money),
            col('total', 'Total', money),
            col('status', 'Status'),
            col('due', 'Due', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('supplier', 'Supplier'),
            field('itemSku', 'Item SKU'),
            field('qty', 'Qty', 'number'),
            field('received', 'Received', 'number'),
            field('unitCost', 'Unit cost', 'number'),
            field('total', 'Total', 'number'),
            field('status', 'Status', 'select', [
              'Draft',
              'Open',
              'Approved',
              'Received',
              'Overdue',
              'Cancelled',
            ]),
            field('due', 'Due', 'date'),
          ]}
        />
      )}
    </div>
  );
}
