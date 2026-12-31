/**
 * Shared view builders: column/field definitions and format kinds.
 */

import { describe, expect, it } from 'vitest';
import { col, date, field, money, num, pctF } from './shared';

describe('col', () => {
  it('builds a column definition', () => {
    expect(col('sku', 'SKU')).toEqual({ key: 'sku', label: 'SKU', format: undefined });
    expect(col('total', 'Total', money).format).toBe('currency');
  });
});

describe('field', () => {
  it('marks identity keys required', () => {
    expect(field('sku', 'SKU').required).toBe(true);
    expect(field('name', 'Name').required).toBe(true);
    expect(field('qty', 'Qty', 'number').required).toBe(false);
  });
  it('carries type and options', () => {
    const f = field('status', 'Status', 'select', ['Open', 'Closed']);
    expect(f.type).toBe('select');
    expect(f.options).toEqual(['Open', 'Closed']);
  });
});

describe('format kinds', () => {
  it('match lib/format kinds', () => {
    expect([money, num, pctF, date]).toEqual(['currency', 'number', 'percent', 'date']);
  });
});
