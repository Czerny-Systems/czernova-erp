/**
 * Table filter/sort/paginate and CSV serialization.
 */
import { describe, expect, it } from 'vitest';
import { toCsv } from './csv';
import { filterRows, paginate, sortRows } from './table';

describe('table utils', () => {
  const rows = [
    { id: '1', name: 'Alpha', n: 3 },
    { id: '2', name: 'beta', n: 1 },
    { id: '3', name: 'Gamma', n: 2 },
  ];
  it('filter case-insensitive', () => expect(filterRows(rows, 'ALPHA')).toHaveLength(1));
  it('filter empty returns all', () => expect(filterRows(rows, ' ')).toHaveLength(3));
  it('sort numeric asc', () => expect(sortRows(rows, 'n', 1).map((r) => r.n)).toEqual([1, 2, 3]));
  it('sort numeric desc', () => expect(sortRows(rows, 'n', -1).map((r) => r.n)).toEqual([3, 2, 1]));
  it('sort text', () => expect(sortRows(rows, 'name', 1)[0].name).toBe('Alpha'));
  it('paginate page 2', () => {
    const p = paginate(rows, 2, 2);
    expect(p.items).toHaveLength(1);
    expect(p.pages).toBe(2);
  });
  it('paginate clamps', () => expect(paginate(rows, 99, 2).page).toBe(2));
  it('csv escapes quotes', () =>
    expect(toCsv([{ a: 'x"y' }], [{ key: 'a', label: 'A' }])).toContain('"x""y"'));
  it('csv header', () =>
    expect(toCsv(rows, [{ key: 'name', label: 'Name' }]).split('\n')[0]).toBe('"Name"'));
});
