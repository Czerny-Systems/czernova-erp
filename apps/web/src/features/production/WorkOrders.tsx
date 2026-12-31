/**
 * Work orders with progress, scrap and release actions.
 */
import { useStore } from '../../store';
import { DataTable, EntityView, GlassCard } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { scrapPct, workOrderProgress } from '../../lib/production';
import { col, date, field, money, num, pctF } from '../shared';

export function WorkOrders() {
  const { data, update } = useStore();
  return (
    <EntityView
      title="Work Orders"
      collection="workOrders"
      kpis={[
        {
          label: 'Open',
          value: String(data.workOrders.filter((w) => w.status !== 'Completed').length),
        },
        {
          label: 'Completed',
          value: String(data.workOrders.filter((w) => w.status === 'Completed').length),
        },
        { label: 'Total cost', value: fmtCurrency(sum(data.workOrders.map((w) => w.cost))) },
      ]}
      cols={[
        col('code', 'Code'),
        col('itemSku', 'Item'),
        col('description', 'Description'),
        col('qty', 'Qty', num),
        col('completed', 'Done', num),
        col('scrap', 'Scrap', num),
        col('workCenter', 'Work center'),
        col('status', 'Status'),
        col('priority', 'Priority'),
        col('due', 'Due', date),
        col('cost', 'Cost', money),
      ]}
      fields={[
        field('code', 'Code'),
        field('itemSku', 'Item SKU'),
        field('description', 'Description'),
        field('qty', 'Qty', 'number'),
        field('completed', 'Completed', 'number'),
        field('scrap', 'Scrap', 'number'),
        field('workCenter', 'Work center'),
        field('status', 'Status', 'select', [
          'Planned',
          'Released',
          'InProgress',
          'OnHold',
          'Completed',
          'Cancelled',
        ]),
        field('priority', 'Priority', 'select', ['Low', 'Normal', 'High', 'Critical']),
        field('start', 'Start', 'date'),
        field('due', 'Due', 'date'),
        field('cost', 'Cost', 'number'),
      ]}
    >
      <GlassCard title="Progress">
        <DataTable
          rows={data.workOrders.map((w) => ({
            id: w.id,
            code: w.code,
            progress: workOrderProgress(w),
            scrapPct: scrapPct(w),
            status: w.status,
          }))}
          cols={[
            col('code', 'Work order'),
            col('progress', 'Progress %', pctF),
            col('scrapPct', 'Scrap %', pctF),
            col('status', 'Status'),
          ]}
        />
        <p>
          <button
            className="btn"
            onClick={() => {
              const w = data.workOrders.find((x) => x.status === 'Planned');
              if (w) update('workOrders', w.id, { status: 'Released' });
            }}
          >
            Release next planned WO
          </button>
        </p>
      </GlassCard>
    </EntityView>
  );
}
