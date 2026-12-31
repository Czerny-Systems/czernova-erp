/**
 * Bill-of-material list; rows open the BOM detail with cost rollup.
 */
import { useStore } from '../../store';
import { EntityView } from '../../components/ui';
import { col, field, money, navigateTo } from '../shared';

export function Boms() {
  const { data } = useStore();
  return (
    <EntityView
      title="Bills of Material"
      collection="boms"
      onRow={(r) => navigateTo(`bom-detail?id=${r.id}`)}
      cols={[
        col('code', 'Code'),
        col('parentSku', 'Parent SKU'),
        col('description', 'Description'),
        col('revision', 'Rev'),
        col('status', 'Status'),
        col('laborCost', 'Labor', money),
        col('overheadCost', 'Overhead', money),
      ]}
      fields={[
        field('code', 'Code'),
        field('parentSku', 'Parent SKU'),
        field('description', 'Description'),
        field('revision', 'Revision'),
        field('status', 'Status', 'select', ['Draft', 'Released', 'Obsolete']),
        field('laborCost', 'Labor cost', 'number'),
        field('overheadCost', 'Overhead cost', 'number'),
      ]}
      kpis={[
        { label: 'BOMs', value: String(data.boms.length) },
        {
          label: 'Released',
          value: String(data.boms.filter((b) => b.status === 'Released').length),
        },
      ]}
    />
  );
}
