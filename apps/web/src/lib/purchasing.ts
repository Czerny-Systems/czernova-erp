/**
 * Purchasing computations: supplier scorecard scoring.
 */

import { round2 } from './math';
import type { Row } from './types';

/** Supplier scorecard score: even blend of on-time and quality percents. */

export function supplierScore(s: Row) {
  return round2(0.5 * (s.onTimePct || 0) + 0.5 * (s.qualityPct || 0));
}
