/**
 * Finance computations: cost variance, AR/AP aging buckets, date spans.
 */

import { pct, round2 } from './math';

/** Actual vs standard variance; favorable when actual is at or under standard. */

export function variance(actual: number, standard: number) {
  const amount = round2(actual - standard);
  return { amount, pct: standard ? round2(pct(amount, standard)) : 0, favorable: amount <= 0 };
}

/** AR/AP aging bucket for a days-overdue count. */

export function agingBucket(daysOverdue: number) {
  return daysOverdue <= 0
    ? 'Current'
    : daysOverdue <= 30
      ? '1-30'
      : daysOverdue <= 60
        ? '31-60'
        : daysOverdue <= 90
          ? '61-90'
          : '90+';
}

/** Whole days from date a to date b (negative when b is earlier). */

export function daysBetween(a: string, b: string) {
  return Math.round((new Date(b).getTime() - new Date(a).getTime()) / 86400000);
}
