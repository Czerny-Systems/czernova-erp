/**
 * Statistical process control: control limits and process capability (Cpk).
 */

import { avg, round2, sum } from './math';

/** Mean, sample standard deviation and mean +/- 3 sigma control limits with per-point flags. */

export function spcStats(values: number[]) {
  const mean = avg(values);
  const sd =
    values.length > 1
      ? Math.sqrt(sum(values.map((v) => (v - mean) ** 2)) / (values.length - 1))
      : 0;
  const ucl = mean + 3 * sd,
    lcl = mean - 3 * sd;
  return {
    mean: round2(mean),
    sd: round2(sd),
    ucl: round2(ucl),
    lcl: round2(lcl),
    points: values.map((value, index) => ({
      index,
      value,
      mean: round2(mean),
      ucl: round2(ucl),
      lcl: round2(lcl),
      outOfControl: value > ucl || value < lcl,
    })),
  };
}

/** Process capability index against upper/lower specification limits. */

export function cpk(values: number[], usl: number, lsl: number) {
  const { mean, sd } = spcStats(values);
  if (!sd) return 0;
  return round2(Math.min((usl - mean) / (3 * sd), (mean - lsl) / (3 * sd)));
}
