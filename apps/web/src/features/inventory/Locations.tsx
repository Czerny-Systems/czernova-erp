/**
 * Warehouse locations and utilization.
 */
import { EntityView } from '../../components/ui';
import { col, field, num, pctF } from '../shared';

export const Locations = () => (
  <EntityView
    title="Locations"
    collection="locations"
    cols={[
      col('code', 'Code'),
      col('name', 'Name'),
      col('plant', 'Plant'),
      col('type', 'Type'),
      col('capacity', 'Capacity', num),
      col('utilization', 'Utilization %', pctF),
      col('status', 'Status'),
    ]}
    fields={[
      field('code', 'Code'),
      field('name', 'Name'),
      field('plant', 'Plant', 'select', ['Derry Plant', 'Nashua Plant']),
      field('type', 'Type', 'select', ['Rack', 'Bulk', 'Quarantine', 'Staging']),
      field('capacity', 'Capacity', 'number'),
      field('utilization', 'Utilization %', 'number'),
      field('status', 'Status', 'select', ['Active', 'Blocked']),
    ]}
  />
);
