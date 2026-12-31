/**
 * Small numeric helpers shared by every ERP computation module.
 */

/** Sum a list of numbers, treating non-numeric entries as zero. */

export const sum = (a: number[]) => a.reduce((s, x) => s + (Number(x) || 0), 0);

/** Arithmetic mean; zero for an empty list. */

export const avg = (a: number[]) => (a.length ? sum(a) / a.length : 0);

/** Constrain a value to the inclusive [lo, hi] range. */

export const clamp = (v: number, lo: number, hi: number) => Math.min(hi, Math.max(lo, v));

/** Percentage of numerator over denominator; zero when denominator is zero. */

export const pct = (n: number, d: number) => (d === 0 ? 0 : (n / d) * 100);

/** Round to two decimal places (cents / hundredths of a percent). */

export const round2 = (v: number) => Math.round(v * 100) / 100;
