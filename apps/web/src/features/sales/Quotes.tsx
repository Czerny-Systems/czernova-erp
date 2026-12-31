/**
 * Sales quotes and their validity.
 */
import { EntityView } from '../../components/ui';
import { col, date, field, money, num } from '../shared';

export const Quotes = () => (
  <EntityView
    title="Quotes"
    collection="quotes"
    cols={[
      col('code', 'Code'),
      col('customer', 'Customer'),
      col('itemSku', 'Item'),
      col('qty', 'Qty', num),
      col('price', 'Price', money),
      col('total', 'Total', money),
      col('status', 'Status'),
      col('validUntil', 'Valid until', date),
    ]}
    fields={[
      field('code', 'Code'),
      field('customer', 'Customer'),
      field('itemSku', 'Item SKU'),
      field('qty', 'Qty', 'number'),
      field('price', 'Price', 'number'),
      field('total', 'Total', 'number'),
      field('status', 'Status', 'select', ['Draft', 'Sent', 'Accepted', 'Expired']),
      field('validUntil', 'Valid until', 'date'),
    ]}
  />
);
