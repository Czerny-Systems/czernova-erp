/**
 * Deterministic seed helpers. All demo dates are fixed in 2026.
 */

/** Fixed demo date in 2026: demoDate(12, 25) -> '2026-12-25'. */
export const demoDate = (month: number, day: number): string =>
  `2026-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
