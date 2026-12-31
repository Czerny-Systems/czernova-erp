/**
 * Cycle count tasks with expected vs counted variance.
 */
import { useStore } from '../../store';
import { EntityView } from '../../components/ui';
import { sum } from '../../lib/math';
import { col, date, field, num } from '../shared';

export function CycleCounts() {
  const { data } = useStore();
  return (
    <EntityView
      title="Cycle Counts"
      collection="cycleCounts"
      kpis={[
        { label: 'Counts', value: String(data.cycleCounts.length) },
        { label: 'Net variance', value: String(sum(data.cycleCounts.map((c) => c.variance))) },
        {
          label: 'Completed',
          value: String(data.cycleCounts.filter((c) => c.status === 'Completed').length),
        },
      ]}
      cols={[
        col('code', 'Code'),
        col('location', 'Location'),
        col('itemSku', 'Item'),
        col('expected', 'Expected', num),
        col('counted', 'Counted', num),
        col('variance', 'Variance', num),
        col('status', 'Status'),
        col('assignee', 'Assignee'),
        col('due', 'Due', date),
      ]}
      fields={[
        field('code', 'Code'),
        field('location', 'Location'),
        field('itemSku', 'Item SKU'),
        field('expected', 'Expected', 'number'),
        field('counted', 'Counted', 'number'),
        field('variance', 'Variance', 'number'),
        field('status', 'Status', 'select', ['Scheduled', 'InProgress', 'Completed']),
        field('assignee', 'Assignee'),
        field('due', 'Due', 'date'),
      ]}
    />
  );
}
