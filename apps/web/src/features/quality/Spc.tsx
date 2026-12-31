/**
 * Statistical process control chart for a measured characteristic.
 */
import { DataTable, GlassCard, KpiCard, PageHeader } from '../../components/ui';
import { SpcChart } from '../../components/charts';
import { cpk, spcStats } from '../../lib/quality';
import { col } from '../shared';
import { spcValues } from '../../data';

export function Spc() {
  const stats = spcStats(spcValues);
  return (
    <div className="view">
      <PageHeader
        title="SPC — Shaft diameter (mm)"
        subtitle="Demo measurements for WIP-2003; control limits computed as mean ± 3σ."
      />
      <div className="kpi-grid">
        <KpiCard label="Mean" value={String(stats.mean)} />
        <KpiCard label="Std dev" value={String(stats.sd)} />
        <KpiCard label="UCL / LCL" value={`${stats.ucl} / ${stats.lcl}`} />
        <KpiCard
          label="Out of control"
          value={String(stats.points.filter((p) => p.outOfControl).length)}
        />
        <KpiCard label="Cpk (40.15/39.85)" value={String(cpk(spcValues, 40.15, 39.85))} />
      </div>
      <GlassCard title="Control chart">
        <SpcChart points={stats.points} />
      </GlassCard>
      <GlassCard title="Certificates">
        <DataTable
          rows={[
            {
              id: '1',
              code: 'CERT-1',
              itemSku: 'FG-3001',
              type: 'Certificate of conformance',
              status: 'Issued',
            },
            {
              id: '2',
              code: 'CERT-2',
              itemSku: 'RM-1003',
              type: 'Material test report',
              status: 'Received',
            },
          ]}
          cols={[
            col('code', 'Code'),
            col('itemSku', 'Item'),
            col('type', 'Type'),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </div>
  );
}
