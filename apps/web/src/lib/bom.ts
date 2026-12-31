/**
 * Bill-of-material cost rollup and where-used lookup.
 */

import { pct, round2, sum } from './math';
import type { Row } from './types';

/** Material cost of one parent unit, including line scrap percentages. */

export function bomMaterialCost(bom: Row) {
  return round2(
    sum((bom.lines || []).map((l: Row) => l.qty * l.unitCost * (1 + (l.scrapPct || 0) / 100))),
  );
}

/** Full unit cost rollup: material + labor + overhead, with cost mix percents. */

export function costRollup(bom: Row) {
  const material = bomMaterialCost(bom);
  const labor = bom.laborCost || 0,
    overhead = bom.overheadCost || 0;
  const total = round2(material + labor + overhead);
  return {
    material,
    labor,
    overhead,
    total,
    materialPct: round2(pct(material, total)),
    laborPct: round2(pct(labor, total)),
    overheadPct: round2(pct(overhead, total)),
  };
}

/** BOMs that consume the given SKU as a component. */

export function whereUsed(boms: Row[], sku: string) {
  return boms.filter((b) => (b.lines || []).some((l: Row) => l.itemSku === sku));
}
