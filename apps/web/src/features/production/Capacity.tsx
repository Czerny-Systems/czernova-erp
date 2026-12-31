/**
 * Work-center capacity load against available hours.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { BarChart } from '../../components/charts';
import { capacityLoad } from '../../lib/production';
import { col, num, pctF } from '../shared';

export function Capacity() {
  const { data } = useStore();
  const rows: any[] = data.workCenters.map((w) => ({ ...w, load: capacityLoad(w) }));
  return (
    <div className="view">
      <PageHeader title="Capacity" subtitle="Load vs capacity per work center (computed)." />
      <GlassCard title="Load %">
        <BarChart data={rows.map((r) => ({ label: r.name, value: r.load }))} />
      </GlassCard>
      <GlassCard>
        <DataTable
          rows={rows}
          cols={[
            col('code', 'Code'),
            col('name', 'Work center'),
            col('plant', 'Plant'),
            col('capacityHrs', 'Capacity hrs', num),
            col('loadedHrs', 'Loaded hrs', num),
            col('load', 'Load %', pctF),
            col('efficiency', 'Efficiency %', pctF),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </div>
  );
}
