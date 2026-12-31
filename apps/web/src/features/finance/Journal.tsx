/**
 * General-ledger journal entries, debits vs credits.
 */
import { useStore } from '../../store';
import { EntityView } from '../../components/ui';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { col, date, field, money } from '../shared';

export function Journal() {
  const { data } = useStore();
  const deb = sum(data.journal.map((j) => j.debit)),
    cred = sum(data.journal.map((j) => j.credit));
  return (
    <EntityView
      title="General Journal"
      collection="journal"
      kpis={[
        { label: 'Debits', value: fmtCurrency(deb) },
        { label: 'Credits', value: fmtCurrency(cred) },
        { label: 'Difference', value: fmtCurrency(deb - cred) },
      ]}
      cols={[
        col('code', 'Code'),
        col('date', 'Date', date),
        col('account', 'Account'),
        col('description', 'Description'),
        col('debit', 'Debit', money),
        col('credit', 'Credit', money),
        col('status', 'Status'),
      ]}
      fields={[
        field('code', 'Code'),
        field('date', 'Date', 'date'),
        field('account', 'Account'),
        field('description', 'Description'),
        field('debit', 'Debit', 'number'),
        field('credit', 'Credit', 'number'),
        field('status', 'Status', 'select', ['Draft', 'Posted']),
      ]}
    />
  );
}
