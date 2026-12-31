/**
 * Lot-tracked inventory with expiry and quarantine status.
 */
import { EntityView } from '../../components/ui';
import { col, date, field, num } from '../shared';

export const Lots = () => (
  <EntityView
    title="Lots & Serials"
    collection="lots"
    cols={[
      col('itemSku', 'Item'),
      col('lot', 'Lot'),
      col('qty', 'Qty', num),
      col('location', 'Location'),
      col('expiry', 'Expiry', date),
      col('status', 'Status'),
    ]}
    fields={[
      field('itemSku', 'Item SKU'),
      field('lot', 'Lot'),
      field('qty', 'Qty', 'number'),
      field('location', 'Location'),
      field('expiry', 'Expiry', 'date'),
      field('status', 'Status', 'select', ['Available', 'Quarantine', 'Consumed']),
    ]}
  />
);
