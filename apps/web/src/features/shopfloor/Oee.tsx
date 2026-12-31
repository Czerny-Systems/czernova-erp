/**
 * Overall equipment effectiveness by work center.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, KpiCard, PageHeader } from '../../components/ui';
import { BarChart } from '../../components/charts';
import { fmtPct } from '../../lib/format';
import { avg, sum } from '../../lib/math';
import { oeeCalc } from '../../lib/production';
import { col, pctF } from '../shared';

export function Oee() {
  const { data } = useStore();
  const rows: any[] = data.oee.map((o) => ({
    ...o,
    computed: oeeCalc(o.availability, o.performance, o.quality),
  }));
  return (
    <div className="view">
      <PageHeader
        title="OEE"
        subtitle="Availability × Performance × Quality, computed per work center."
      />
      <div className="kpi-grid">
        <KpiCard label="Plant OEE" value={fmtPct(avg(rows.map((r) => r.computed)))} />
        <KpiCard
          label="Best center"
          value={
            rows.reduce((a, b) => (b.computed > a.computed ? b : a), rows[0])?.workCenter || '—'
          }
        />
        <KpiCard
          label="Downtime minutes"
          value={String(sum(data.downtime.map((d) => d.minutes)))}
        />
      </div>
      <GlassCard title="OEE by work center">
        <BarChart
          data={rows.map((r) => ({ label: r.workCenter, value: r.computed }))}
          color="#34d399"
        />
      </GlassCard>
      <GlassCard>
        <DataTable
          rows={rows}
          cols={[
            col('workCenter', 'Work center'),
            col('availability', 'Availability %', pctF),
            col('performance', 'Performance %', pctF),
            col('quality', 'Quality %', pctF),
            col('computed', 'OEE %', pctF),
          ]}
        />
      </GlassCard>
    </div>
  );
}
