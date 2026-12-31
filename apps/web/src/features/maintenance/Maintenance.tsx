/**
 * Assets, preventive schedules, requests and spares (tabbed).
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { DataTable, EntityView, GlassCard, Tabs } from '../../components/ui';
import { col, date, field, money, num } from '../shared';

export function Maintenance() {
  const [tab, setTab] = useState('Assets');
  return (
    <div className="view">
      <Tabs tabs={['Assets', 'Schedules', 'Requests', 'Spares']} active={tab} onChange={setTab} />
      {tab === 'Assets' && (
        <EntityView
          title="Assets"
          collection="assets"
          cols={[
            col('code', 'Code'),
            col('name', 'Name'),
            col('type', 'Type'),
            col('plant', 'Plant'),
            col('status', 'Status'),
            col('criticality', 'Criticality'),
            col('nextService', 'Next service', date),
            col('value', 'Value', money),
          ]}
          fields={[
            field('code', 'Code'),
            field('name', 'Name'),
            field('type', 'Type'),
            field('plant', 'Plant', 'select', ['Derry Plant', 'Nashua Plant']),
            field('status', 'Status', 'select', ['Running', 'Maintenance', 'Down']),
            field('criticality', 'Criticality', 'select', ['Low', 'Medium', 'High', 'Critical']),
            field('lastService', 'Last service', 'date'),
            field('nextService', 'Next service', 'date'),
            field('value', 'Value', 'number'),
          ]}
        />
      )}
      {tab === 'Schedules' && (
        <EntityView
          title="Preventive Maintenance"
          collection="maintenanceSchedules"
          cols={[
            col('code', 'Code'),
            col('asset', 'Asset'),
            col('task', 'Task'),
            col('frequency', 'Frequency'),
            col('nextDue', 'Next due', date),
            col('status', 'Status'),
            col('assignee', 'Assignee'),
          ]}
          fields={[
            field('code', 'Code'),
            field('asset', 'Asset'),
            field('task', 'Task'),
            field('frequency', 'Frequency', 'select', ['Weekly', 'Monthly', 'Quarterly', 'Annual']),
            field('nextDue', 'Next due', 'date'),
            field('status', 'Status', 'select', ['Scheduled', 'Overdue', 'Completed']),
            field('assignee', 'Assignee'),
          ]}
        />
      )}
      {tab === 'Requests' && (
        <EntityView
          title="Maintenance Requests"
          collection="maintenanceRequests"
          cols={[
            col('code', 'Code'),
            col('asset', 'Asset'),
            col('issue', 'Issue'),
            col('priority', 'Priority'),
            col('status', 'Status'),
            col('requested', 'Requested', date),
            col('assignee', 'Assignee'),
          ]}
          fields={[
            field('code', 'Code'),
            field('asset', 'Asset'),
            field('issue', 'Issue'),
            field('priority', 'Priority', 'select', ['Low', 'Normal', 'High', 'Critical']),
            field('status', 'Status', 'select', ['Open', 'InProgress', 'Completed']),
            field('requested', 'Requested', 'date'),
            field('assignee', 'Assignee'),
          ]}
        />
      )}
      {tab === 'Spares' && <Spares />}
    </div>
  );
}
function Spares() {
  const { data } = useStore();
  const rows = data.items.filter((i) =>
    ['RM-1006', 'RM-1014', 'RM-1019', 'RM-1020'].includes(i.sku),
  );
  return (
    <GlassCard title="Critical spares (from inventory)">
      <DataTable
        rows={rows}
        cols={[
          col('sku', 'SKU'),
          col('name', 'Name'),
          col('onHand', 'On hand', num),
          col('reorderPoint', 'Reorder pt', num),
          col('location', 'Location'),
          col('status', 'Status'),
        ]}
      />
    </GlassCard>
  );
}
