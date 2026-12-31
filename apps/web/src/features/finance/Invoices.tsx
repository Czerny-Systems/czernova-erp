/**
 * Customer invoices and outstanding balances.
 */
import { useStore } from '../../store';
import { DataTable, EntityView, GlassCard } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { col, date, field, money } from '../shared';

export function Invoices() {
  const { data, update } = useStore();
  return (
    <EntityView
      title="Invoices"
      collection="invoices"
      kpis={[
        {
          label: 'Outstanding',
          value: fmtCurrency(sum(data.invoices.map((i) => i.amount - i.paid))),
        },
        {
          label: 'Overdue',
          value: String(data.invoices.filter((i) => i.status === 'Overdue').length),
        },
      ]}
      cols={[
        col('code', 'Code'),
        col('customer', 'Customer'),
        col('amount', 'Amount', money),
        col('paid', 'Paid', money),
        col('status', 'Status'),
        col('issued', 'Issued', date),
        col('due', 'Due', date),
      ]}
      fields={[
        field('code', 'Code'),
        field('customer', 'Customer'),
        field('amount', 'Amount', 'number'),
        field('paid', 'Paid', 'number'),
        field('status', 'Status', 'select', ['Open', 'Paid', 'Overdue']),
        field('issued', 'Issued', 'date'),
        field('due', 'Due', 'date'),
      ]}
    >
      <GlassCard title="Record payment">
        <DataTable
          rows={data.invoices.filter((i) => i.paid < i.amount)}
          cols={[
            col('code', 'Invoice'),
            col('customer', 'Customer'),
            col('amount', 'Amount', money),
            col('paid', 'Paid', money),
          ]}
          actions={(r) => (
            <button
              className="btn small primary"
              onClick={() => update('invoices', r.id, { paid: r.amount, status: 'Paid' })}
            >
              Pay in full (demo)
            </button>
          )}
        />
      </GlassCard>
    </EntityView>
  );
}
