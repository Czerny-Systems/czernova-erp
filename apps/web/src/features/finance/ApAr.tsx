/**
 * Accounts payable and receivable with aging (tabbed).
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { DataTable, GlassCard, KpiCard, PageHeader, Tabs } from '../../components/ui';
import { DonutChart } from '../../components/charts';
import { fmtCurrency } from '../../lib/format';
import { sum } from '../../lib/math';
import { groupCount } from '../../lib/table';
import { col, date, money } from '../shared';

export function ApAr() {
  const [tab, setTab] = useState('Receivables');
  const { data } = useStore();
  const rows = tab === 'Receivables' ? data.ar : data.ap;
  return (
    <div className="view">
      <PageHeader title="AP / AR" subtitle="Aging computed from demo balances." />
      <Tabs tabs={['Receivables', 'Payables']} active={tab} onChange={setTab} />
      <div className="kpi-grid">
        <KpiCard label="Outstanding" value={fmtCurrency(sum(rows.map((r) => r.amount - r.paid)))} />
        <KpiCard
          label="Overdue"
          value={String(rows.filter((r) => r.status === 'Overdue').length)}
        />
      </div>
      <GlassCard title="Aging">
        <DonutChart data={groupCount(rows, 'aging')} />
      </GlassCard>
      <GlassCard>
        <DataTable
          rows={rows}
          cols={[
            col('code', 'Code'),
            col('party', 'Party'),
            col('amount', 'Amount', money),
            col('paid', 'Paid', money),
            col('due', 'Due', date),
            col('aging', 'Aging'),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </div>
  );
}
