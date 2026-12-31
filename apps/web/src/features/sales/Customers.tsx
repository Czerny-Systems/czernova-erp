/**
 * Customers with credit limits and receivable balances.
 */
import { useStore } from '../../store';
import { EntityView } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { col, field, money } from '../shared';

export const Customers = () => {
  const { data } = useStore();
  return (
    <EntityView
      title="Customers"
      collection="customers"
      kpis={[
        { label: 'Customers', value: String(data.customers.length) },
        {
          label: 'Receivables balance',
          value: fmtCurrency(sum(data.customers.map((c) => c.balance))),
        },
      ]}
      cols={[
        col('code', 'Code'),
        col('name', 'Name'),
        col('segment', 'Segment'),
        col('contact', 'Contact'),
        col('creditLimit', 'Credit limit', money),
        col('balance', 'Balance', money),
        col('status', 'Status'),
      ]}
      fields={[
        field('code', 'Code'),
        field('name', 'Name'),
        field('segment', 'Segment'),
        field('contact', 'Contact'),
        field('email', 'Email'),
        field('creditLimit', 'Credit limit', 'number'),
        field('balance', 'Balance', 'number'),
        field('status', 'Status', 'select', ['Active', 'Credit Hold', 'Inactive']),
      ]}
    />
  );
};
