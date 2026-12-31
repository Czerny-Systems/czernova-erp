/**
 * Outbound shipments and tracking.
 */
import { EntityView } from '../../components/ui';
import { col, date, field, num } from '../shared';

export const Shipments = () => (
  <EntityView
    title="Shipments"
    collection="shipments"
    cols={[
      col('code', 'Code'),
      col('salesOrder', 'Sales order'),
      col('customer', 'Customer'),
      col('carrier', 'Carrier'),
      col('tracking', 'Tracking'),
      col('status', 'Status'),
      col('shipDate', 'Ship date', date),
      col('weightLb', 'Weight lb', num),
    ]}
    fields={[
      field('code', 'Code'),
      field('salesOrder', 'Sales order'),
      field('customer', 'Customer'),
      field('carrier', 'Carrier'),
      field('tracking', 'Tracking'),
      field('status', 'Status', 'select', ['Packed', 'Shipped', 'In Transit', 'Delivered']),
      field('shipDate', 'Ship date', 'date'),
      field('weightLb', 'Weight lb', 'number'),
    ]}
  />
);
