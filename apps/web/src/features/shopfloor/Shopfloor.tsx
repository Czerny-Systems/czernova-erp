/**
 * Shop-floor terminal: clock in, post consumption and scrap.
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader, Toggle } from '../../components/ui';
import { col, date, num } from '../shared';

export function Shopfloor() {
  const { data, add, notify } = useStore();
  const [wo, setWo] = useState(data.workOrders[0]?.code || '');
  const [qty, setQty] = useState(1);
  const [clocked, setClocked] = useState(false);
  return (
    <div className="view">
      <PageHeader
        title="Shop Floor"
        subtitle="Clock, consumption and scrap posting against the demo store."
      />
      <div className="grid2">
        <GlassCard title="Labor clock">
          <Toggle
            label={clocked ? 'Clocked in' : 'Clocked out'}
            value={clocked}
            onChange={(v) => {
              setClocked(v);
              notify(v ? 'Clocked in (demo)' : 'Clocked out (demo)');
            }}
          />
        </GlassCard>
        <GlassCard title="Post production">
          <label className="field">
            <span>Work order</span>
            <select value={wo} onChange={(e) => setWo(e.target.value)}>
              {data.workOrders.map((w) => (
                <option key={w.id}>{w.code}</option>
              ))}
            </select>
          </label>
          <label className="field">
            <span>Qty completed</span>
            <input type="number" value={qty} onChange={(e) => setQty(Number(e.target.value))} />
          </label>
          <p style={{ display: 'flex', gap: 8 }}>
            <button className="btn primary" onClick={() => notify(`Posted ${qty} to ${wo} (demo)`)}>
              Post completion
            </button>
            <button
              className="btn"
              onClick={() => {
                add('downtime', {
                  workCenter: 'Assembly 1',
                  reason: 'Operator reported',
                  minutes: 15,
                  date: '2026-12-30',
                  status: 'Open',
                });
              }}
            >
              Log downtime
            </button>
          </p>
        </GlassCard>
      </div>
      <GlassCard title="Downtime">
        <DataTable
          rows={data.downtime}
          cols={[
            col('workCenter', 'Work center'),
            col('reason', 'Reason'),
            col('minutes', 'Minutes', num),
            col('date', 'Date', date),
            col('status', 'Status'),
          ]}
        />
      </GlassCard>
    </div>
  );
}
