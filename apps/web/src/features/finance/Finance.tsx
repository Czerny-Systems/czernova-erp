/**
 * Chart of accounts with revenue/expense summary.
 */
import { useStore } from '../../store';
import { EntityView, GlassCard } from '../../components/ui';
import { BarChart } from '../../components/charts';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { groupSum } from '../../lib/table';
import { col, field, money } from '../shared';

export function Finance() {
  const { data } = useStore();
  const rev = sum(
    data.accounts.filter((a) => a.type === 'Revenue').map((a) => Math.abs(a.balance)),
  );
  const exp = sum(
    data.accounts.filter((a) => a.type === 'Expense').map((a) => Math.abs(a.balance)),
  );
  return (
    <EntityView
      title="Chart of Accounts"
      collection="accounts"
      kpis={[
        { label: 'Revenue (demo GL)', value: fmtCurrency(rev) },
        { label: 'Expenses (demo GL)', value: fmtCurrency(exp) },
        { label: 'Accounts', value: String(data.accounts.length) },
      ]}
      cols={[
        col('code', 'Code'),
        col('name', 'Account'),
        col('type', 'Type'),
        col('balance', 'Balance', money),
        col('status', 'Status'),
      ]}
      fields={[
        field('code', 'Code'),
        field('name', 'Name'),
        field('type', 'Type', 'select', ['Asset', 'Liability', 'Equity', 'Revenue', 'Expense']),
        field('balance', 'Balance', 'number'),
        field('status', 'Status', 'select', ['Active', 'Inactive']),
      ]}
    >
      <GlassCard title="Balance by type">
        <BarChart
          data={groupSum(
            data.accounts.map((a) => ({ ...a, abs: Math.abs(a.balance) })),
            'type',
            'abs',
          )}
        />
      </GlassCard>
    </EntityView>
  );
}
