/**
 * Read-only audit log of demo events.
 */
import { EntityView } from '../../components/ui';
import { col, date } from '../shared';

export const Audit = () => (
  <EntityView
    title="Audit Log"
    collection="auditLog"
    readOnly
    cols={[
      col('code', 'Code'),
      col('actor', 'Actor'),
      col('action', 'Action'),
      col('entity', 'Entity'),
      col('detail', 'Detail'),
      col('at', 'At', date),
    ]}
    fields={[]}
  />
);
