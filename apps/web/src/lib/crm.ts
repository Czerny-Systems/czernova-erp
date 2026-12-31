/**
 * CRM computations: probability-weighted sales pipeline.
 */

import { round2, sum } from './math';
import type { Row } from './types';

/** Probability-weighted value of the opportunity pipeline. */

export function weightedPipeline(opps: Row[]) {
  return round2(sum(opps.map((o) => ((o.value || 0) * (o.probability || 0)) / 100)));
}
