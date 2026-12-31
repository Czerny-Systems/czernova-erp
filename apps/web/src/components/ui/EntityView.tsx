/**
 * Generic CRUD view: KPI strip, DataTable, and create/edit modal for a collection.
 */
import React, { useState } from 'react';
import type { Row } from '../../lib/types';
import { useStore } from '../../store';
import { DataTable } from './DataTable';
import { FormField } from './FormField';
import { GlassCard } from './GlassCard';
import { KpiCard } from './KpiCard';
import { Modal } from './Modal';
import type { Col, Field } from './types';

export function EntityView({
  title,
  subtitle,
  collection,
  cols,
  fields,
  kpis,
  children,
  rowsOverride,
  readOnly,
  onRow,
}: {
  title: string;
  subtitle?: string;
  collection: string;
  cols: Col[];
  fields: Field[];
  kpis?: { label: string; value: string; sub?: string }[];
  children?: React.ReactNode;
  rowsOverride?: Row[];
  readOnly?: boolean;
  onRow?: (r: Row) => void;
}) {
  const store = useStore();
  const rows = rowsOverride || store.data[collection] || [];
  const [editing, setEditing] = useState<Row | null>(null);
  const [creating, setCreating] = useState(false);
  const [form, setForm] = useState<Row>({});
  const openCreate = () => {
    const f: Row = {};
    fields.forEach(
      (x) => (f[x.key] = x.type === 'number' ? 0 : x.type === 'checkbox' ? false : ''),
    );
    setForm(f);
    setCreating(true);
  };
  const openEdit = (r: Row) => {
    setForm({ ...r });
    setEditing(r);
  };
  const save = (e: React.FormEvent) => {
    e.preventDefault();
    if (editing) store.update(collection, editing.id, form);
    else store.add(collection, form);
    setEditing(null);
    setCreating(false);
  };
  return (
    <div className="view">
      <div className="view-head">
        <div>
          <h1>{title}</h1>
          {subtitle && <p>{subtitle}</p>}
        </div>
        {!readOnly && (
          <button className="btn primary" onClick={openCreate}>
            + New
          </button>
        )}
      </div>
      {kpis && (
        <div className="kpi-grid">
          {kpis.map((k) => (
            <KpiCard key={k.label} {...k} />
          ))}
        </div>
      )}
      {children}
      <GlassCard>
        <DataTable
          rows={rows}
          cols={cols}
          onRow={onRow}
          actions={
            readOnly
              ? undefined
              : (r) => (
                  <span className="row-actions">
                    <button className="btn small ghost" onClick={() => openEdit(r)}>
                      Edit
                    </button>
                    <button
                      className="btn small danger"
                      onClick={() => {
                        if (confirm('Delete this demo record?')) store.remove(collection, r.id);
                      }}
                    >
                      Delete
                    </button>
                  </span>
                )
          }
        />
      </GlassCard>
      {(creating || editing) && (
        <Modal
          title={`${editing ? 'Edit' : 'New'} — ${title}`}
          onClose={() => {
            setCreating(false);
            setEditing(null);
          }}
        >
          <form onSubmit={save} className="form-grid">
            {fields.map((f) => (
              <FormField
                key={f.key}
                field={f}
                value={form[f.key]}
                onChange={(v) => setForm({ ...form, [f.key]: v })}
              />
            ))}
            <div className="form-actions">
              <button
                type="button"
                className="btn ghost"
                onClick={() => {
                  setCreating(false);
                  setEditing(null);
                }}
              >
                Cancel
              </button>
              <button className="btn primary" type="submit">
                Save
              </button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  );
}
