/**
 * Display formatting: currency, percent, dates.
 */
import { describe, expect, it } from 'vitest';
import { fmtCurrency, fmtDate, fmtNumber, fmtPct, formatValue } from './format';

describe('formatting', () => {
  it.each([
    [0, '$0'],
    [1234, '$1,234'],
    [99.5, '$99.50'],
  ])('currency %s', (v, s) => expect(fmtCurrency(v as number)).toBe(s));
  it('percent', () => expect(fmtPct(12.345)).toBe('12.3%'));
  it('number', () => expect(fmtNumber(1234.5)).toBe('1,234.5'));
  it('date valid', () => expect(fmtDate('2026-12-25')).toContain('2026'));
  it('date invalid passthrough', () => expect(fmtDate('n/a')).toBe('n/a'));
  it.each([
    [null, '—'],
    ['', '—'],
    [true, 'Yes'],
    [false, 'No'],
  ])('formatValue %s', (v, s) => expect(formatValue(v)).toBe(s));
  it('formatValue currency', () => expect(formatValue(10, 'currency')).toBe('$10.00'));
});
