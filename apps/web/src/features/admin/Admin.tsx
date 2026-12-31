/**
 * Administration: users, roles, plants, webhooks, import/export (tabbed).
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { DataTable, EntityView, GlassCard, Tabs } from '../../components/ui';
import { downloadCsv, toCsv } from '../../lib/csv';
import { col, date, field, num } from '../shared';

export function Admin() {
  const [tab, setTab] = useState('Users');
  return (
    <div className="view">
      <Tabs
        tabs={['Users', 'Roles', 'Plants', 'Webhooks', 'Import / Export']}
        active={tab}
        onChange={setTab}
      />
      {tab === 'Users' && (
        <EntityView
          title="Users"
          collection="users"
          cols={[
            col('code', 'Code'),
            col('name', 'Name'),
            col('email', 'Email'),
            col('role', 'Role'),
            col('plant', 'Plant'),
            col('status', 'Status'),
            col('lastLogin', 'Last login', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('name', 'Name'),
            field('email', 'Email'),
            field('role', 'Role'),
            field('plant', 'Plant', 'select', ['Derry Plant', 'Nashua Plant']),
            field('status', 'Status', 'select', ['Active', 'Disabled']),
            field('lastLogin', 'Last login', 'date'),
          ]}
        />
      )}
      {tab === 'Roles' && (
        <EntityView
          title="Roles"
          collection="roles"
          cols={[
            col('code', 'Code'),
            col('name', 'Role'),
            col('permissions', 'Permissions', num),
            col('users', 'Users', num),
            col('status', 'Status'),
          ]}
          fields={[
            field('code', 'Code'),
            field('name', 'Name'),
            field('permissions', 'Permissions', 'number'),
            field('users', 'Users', 'number'),
            field('status', 'Status', 'select', ['Active', 'Inactive']),
          ]}
        />
      )}
      {tab === 'Plants' && (
        <GlassCard title="Plants">
          <DataTable
            rows={[
              { id: '1', name: 'Derry Plant', city: 'Derry, NH (demo)', status: 'Active' },
              { id: '2', name: 'Nashua Plant', city: 'Nashua, NH (demo)', status: 'Active' },
            ]}
            cols={[col('name', 'Plant'), col('city', 'Location'), col('status', 'Status')]}
          />
        </GlassCard>
      )}
      {tab === 'Webhooks' && (
        <EntityView
          title="Webhooks"
          collection="webhooks"
          cols={[
            col('code', 'Code'),
            col('url', 'URL'),
            col('events', 'Events'),
            col('status', 'Status'),
            col('lastDelivery', 'Last delivery', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('url', 'URL'),
            field('events', 'Events'),
            field('status', 'Status', 'select', ['Active', 'Paused']),
            field('lastDelivery', 'Last delivery', 'date'),
          ]}
        />
      )}
      {tab === 'Import / Export' && <ImportExport />}
    </div>
  );
}
function ImportExport() {
  const { data, notify } = useStore();
  const [entity, setEntity] = useState('items');
  const rows = data[entity] || [];
  const cols = Object.keys(rows[0] || {})
    .slice(0, 8)
    .map((k) => col(k, k));
  return (
    <GlassCard title="Import / Export (demo)">
      <label className="field">
        <span>Entity</span>
        <select value={entity} onChange={(e) => setEntity(e.target.value)}>
          {Object.keys(data).map((k) => (
            <option key={k}>{k}</option>
          ))}
        </select>
      </label>
      <p style={{ display: 'flex', gap: 8 }}>
        <button className="btn" onClick={() => downloadCsv(`${entity}.csv`, toCsv(rows, cols))}>
          Export {entity} CSV
        </button>
        <label className="btn">
          Import CSV
          <input
            type="file"
            accept=".csv"
            hidden
            onChange={(e) =>
              notify(
                e.target.files?.[0]
                  ? `Selected ${e.target.files[0].name} — import is disabled in demo, nothing uploaded.`
                  : 'No file',
              )
            }
          />
        </label>
      </p>
      <p className="muted">
        {rows.length} demo records. Reference data: UoM EA/LB/FT/GAL/HR/BOX · Currency USD · Tax
        codes NH-0, MA-6.25 (demo).
      </p>
    </GlassCard>
  );
}
