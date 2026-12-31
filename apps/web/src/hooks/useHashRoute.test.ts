/**
 * Hash route parsing: paths, params and the dashboard default.
 */

import { describe, expect, it } from 'vitest';
import { parseHashRoute } from './useHashRoute';

describe('parseHashRoute', () => {
  it('empty hash defaults to dashboard', () => {
    expect(parseHashRoute('').path).toBe('dashboard');
    expect(parseHashRoute('#/').path).toBe('dashboard');
  });
  it('parses a plain route', () => {
    expect(parseHashRoute('#/inventory').path).toBe('inventory');
  });
  it('parses query params', () => {
    const route = parseHashRoute('#/item-detail?id=item-1');
    expect(route.path).toBe('item-detail');
    expect(route.params.get('id')).toBe('item-1');
  });
  it('parses search queries', () => {
    const route = parseHashRoute('#/search?q=steel%20sheet');
    expect(route.params.get('q')).toBe('steel sheet');
  });
});
