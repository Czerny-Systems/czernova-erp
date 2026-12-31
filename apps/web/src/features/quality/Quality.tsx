/**
 * Quality inspections with pass rate and defect counts.
 */
import { useStore } from '../../store';
import { EntityView } from '../../components/ui';
import { fmtPct } from '../../lib/format';
import { pct, sum } from '../../lib/math';
import { col, date, field, num } from '../shared';

export const Quality = () => {
  const { data } = useStore();
  return (
    <EntityView
      title="Quality Inspections"
      collection="inspections"
      kpis={[
        {
          label: 'Pass rate',
          value: fmtPct(
            pct(
              data.inspections.filter((i) => i.result === 'Pass').length,
              data.inspections.length,
            ),
          ),
        },
        { label: 'Defects', value: String(sum(data.inspections.map((i) => i.defects))) },
      ]}
      cols={[
        col('code', 'Code'),
        col('itemSku', 'Item'),
        col('type', 'Type'),
        col('sample', 'Sample', num),
        col('defects', 'Defects', num),
        col('result', 'Result'),
        col('inspector', 'Inspector'),
        col('date', 'Date', date),
      ]}
      fields={[
        field('code', 'Code'),
        field('itemSku', 'Item SKU'),
        field('type', 'Type', 'select', ['Receiving', 'In-process', 'Final', 'First article']),
        field('sample', 'Sample', 'number'),
        field('defects', 'Defects', 'number'),
        field('result', 'Result', 'select', ['Pass', 'Fail', 'Conditional']),
        field('inspector', 'Inspector'),
        field('date', 'Date', 'date'),
      ]}
    />
  );
};
