/**
 * Sortable, filterable, paginated table with CSV export and row actions.
 */
import React, { useMemo, useState } from 'react';
import { downloadCsv, toCsv } from '../../lib/csv';
import { formatValue } from '../../lib/format';
import { isStatusColumn } from '../../lib/status';
import { filterRows, paginate, sortRows } from '../../lib/table';
import type { Row } from '../../lib/types';
import { EmptyState } from './EmptyState';
import { SearchInput } from './SearchInput';
import { StatusPill } from './StatusPill';
import type { Col } from './types';

export function DataTable({
  rows,
  cols,
  onRow,
  actions,
}: {
  rows: Row[];
  cols: Col[];
  onRow?: (r: Row) => void;
  actions?: (r: Row) => React.ReactNode;
}) {
  const [q, setQ] = useState('');
  const [sortKey, setSortKey] = useState(cols[0]?.key || '');
  const [dir, setDir] = useState<1 | -1>(1);
  const [page, setPage] = useState(1);
  const [size, setSize] = useState(10);
  const filtered = useMemo(
    () => sortRows(filterRows(rows, q), sortKey, dir),
    [rows, q, sortKey, dir],
  );
  const pg = paginate(filtered, page, size);
  const toggleSort = (k: string) => {
    if (k === sortKey) setDir(dir === 1 ? -1 : 1);
    else {
      setSortKey(k);
      setDir(1);
    }
  };
  return (
    <div>
      <div className="table-tools">
        <SearchInput
          label="Filter table"
          placeholder="Filter…"
          value={q}
          onChange={(v) => {
            setQ(v);
            setPage(1);
          }}
        />
        <select
          aria-label="Page size"
          value={size}
          onChange={(e) => setSize(Number(e.target.value))}
        >
          {[5, 10, 25, 50].map((n) => (
            <option key={n} value={n}>
              {n} / page
            </option>
          ))}
        </select>
        <button
          className="btn ghost"
          onClick={() => downloadCsv('export.csv', toCsv(filtered, cols))}
        >
          Export CSV
        </button>
        <span className="muted">{pg.total} records</span>
      </div>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              {cols.map((c) => (
                <th key={c.key}>
                  <button className="th-btn" onClick={() => toggleSort(c.key)}>
                    {c.label}
                    {sortKey === c.key ? (dir === 1 ? ' ↑' : ' ↓') : ''}
                  </button>
                </th>
              ))}
              {actions && <th>Actions</th>}
            </tr>
          </thead>
          <tbody>
            {pg.items.map((r) => (
              <tr key={r.id} onClick={() => onRow?.(r)} className={onRow ? 'clickable' : ''}>
                {cols.map((c) => (
                  <td key={c.key}>
                    {isStatusColumn(c.key) ? (
                      <StatusPill value={r[c.key]} />
                    ) : (
                      formatValue(r[c.key], c.format)
                    )}
                  </td>
                ))}
                {actions && <td onClick={(e) => e.stopPropagation()}>{actions(r)}</td>}
              </tr>
            ))}
          </tbody>
        </table>
        {pg.total === 0 && <EmptyState />}
      </div>
      <div className="pager">
        <button className="btn ghost" disabled={pg.page <= 1} onClick={() => setPage(pg.page - 1)}>
          ‹ Prev
        </button>
        <span>
          Page {pg.page} of {pg.pages}
        </span>
        <button
          className="btn ghost"
          disabled={pg.page >= pg.pages}
          onClick={() => setPage(pg.page + 1)}
        >
          Next ›
        </button>
      </div>
    </div>
  );
}
/** Generic functional CRUD view: one shared implementation for every module. */
