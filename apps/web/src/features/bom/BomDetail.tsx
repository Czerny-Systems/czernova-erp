/**
 * BOM lines with material/labor/overhead cost rollup.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, KpiCard, PageHeader } from '../../components/ui';
import { costRollup } from '../../lib/bom';
import { fmtCurrency, fmtPct } from '../../lib/format';
import { round2 } from '../../lib/math';
import { col, money, num, pctF } from '../shared';

export function BomDetail({ id }: { id?: string }) {
  const { data } = useStore();
  const bom = data.boms.find((b) => b.id === id) || data.boms[0];
  if (!bom) return null;
  const roll = costRollup(bom);
  return (
    <div className="view">
      <PageHeader title={`${bom.code} Rev ${bom.revision}`} subtitle={bom.description} />
      <div className="kpi-grid">
        <KpiCard
          label="Material"
          value={fmtCurrency(roll.material)}
          sub={fmtPct(roll.materialPct)}
        />
        <KpiCard label="Labor" value={fmtCurrency(roll.labor)} />
        <KpiCard label="Overhead" value={fmtCurrency(roll.overhead)} />
        <KpiCard label="Total cost rollup" value={fmtCurrency(roll.total)} />
      </div>
      <GlassCard title="Components">
        <DataTable
          rows={(bom.lines || []).map((l: any, i: number) => ({
            id: String(i),
            ...l,
            extended: round2(l.qty * l.unitCost * (1 + l.scrapPct / 100)),
          }))}
          cols={[
            col('itemSku', 'Component'),
            col('description', 'Description'),
            col('qty', 'Qty', num),
            col('uom', 'UoM'),
            col('unitCost', 'Unit cost', money),
            col('scrapPct', 'Scrap %', pctF),
            col('extended', 'Extended', money),
          ]}
        />
      </GlassCard>
    </div>
  );
}
