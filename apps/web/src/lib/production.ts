/**
 * Production computations: OEE, work-order progress, scrap, capacity load.
 */

import { clamp, pct, round2 } from './math';
import type { Row } from './types';

/** Overall equipment effectiveness from availability, performance, quality (percents). */

export function oeeCalc(availability: number, performance: number, quality: number) {
  return round2(
    (clamp(availability, 0, 100) * clamp(performance, 0, 100) * clamp(quality, 0, 100)) / 10000,
  );
}

/** Work-order completion percent: completed over planned quantity. */

export function workOrderProgress(wo: Row) {
  return round2(pct(wo.completed || 0, wo.qty || 0));
}

/** Scrap percent of everything produced so far (good + scrap). */

export function scrapPct(wo: Row) {
  return round2(pct(wo.scrap || 0, (wo.completed || 0) + (wo.scrap || 0)));
}

/** Work-center load percent: loaded hours over capacity hours. */

export function capacityLoad(wc: Row) {
  return round2(pct(wc.loadedHrs || 0, wc.capacityHrs || 0));
}
