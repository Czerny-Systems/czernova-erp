/**
 * Production schedule as a Gantt chart of work orders.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { GanttChart } from '../../components/charts';
import { daysBetween } from '../../lib/finance';
import { col, num } from '../shared';

export function Schedule() {
  const { data } = useStore();
  const rows = data.workOrders.map((w) => ({
    label: `${w.code} ${w.itemSku}`,
    start: Math.max(0, daysBetween('2026-12-01', w.start)),
    end: Math.max(1, daysBetween('2026-12-01', w.due)),
    status: w.status,
  }));
  return (
    <div className="view">
      <PageHeader
        title="Production Schedule"
        subtitle="Gantt of demo work orders, December 2026."
      />
      <GlassCard>
        <GanttChart rows={rows} />
      </GlassCard>
      <GlassCard title="Routings">
        <DataTable
          rows={data.routings}
          cols={[
            col('code', 'Code'),
            col('itemSku', 'Item'),
            col('operation', 'Operation'),
            col('workCenter', 'Work center'),
            col('sequence', 'Seq', num),
            col('setupHrs', 'Setup hrs', num),
            col('runHrs', 'Run hrs', num),
          ]}
        />
      </GlassCard>
    </div>
  );
}
