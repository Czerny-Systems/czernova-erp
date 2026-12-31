/**
 * Suppliers with computed scorecard scores.
 */
import { useStore } from '../../store';
import { EntityView, GlassCard } from '../../components/ui';
import { BarChart } from '../../components/charts';
import { fmtCurrency, fmtPct } from '../../lib/format';
import { avg, sum } from '../../lib/math';
import { supplierScore } from '../../lib/purchasing';
import { col, field, money, num, pctF } from '../shared';

export function Suppliers() {
  const { data } = useStore();
  const rows: any[] = data.suppliers.map((s) => ({ ...s, score: supplierScore(s) }));
  return (
    <EntityView
      title="Suppliers"
      collection="suppliers"
      rowsOverride={rows}
      kpis={[
        { label: 'Suppliers', value: String(rows.length) },
        { label: 'Avg score', value: fmtPct(avg(rows.map((r) => r.score))) },
        { label: 'Total spend', value: fmtCurrency(sum(rows.map((r) => r.spend))) },
      ]}
      cols={[
        col('code', 'Code'),
        col('name', 'Name'),
        col('category', 'Category'),
        col('leadTimeDays', 'Lead days', num),
        col('onTimePct', 'On-time %', pctF),
        col('qualityPct', 'Quality %', pctF),
        col('score', 'Score', num),
        col('spend', 'Spend', money),
        col('status', 'Status'),
      ]}
      fields={[
        field('code', 'Code'),
        field('name', 'Name'),
        field('category', 'Category'),
        field('contact', 'Contact'),
        field('email', 'Email'),
        field('leadTimeDays', 'Lead days', 'number'),
        field('onTimePct', 'On-time %', 'number'),
        field('qualityPct', 'Quality %', 'number'),
        field('spend', 'Spend', 'number'),
        field('status', 'Status', 'select', ['Active', 'Watch', 'Inactive']),
      ]}
    >
      <GlassCard title="Scorecard">
        <BarChart data={rows.map((r) => ({ label: r.code, value: r.score }))} />
      </GlassCard>
    </EntityView>
  );
}
