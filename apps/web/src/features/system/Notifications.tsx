/**
 * Notification inbox; mark items read.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader, StatusPill } from '../../components/ui';
import { col, date } from '../shared';

export function Notifications() {
  const { data, update } = useStore();
  return (
    <div className="view">
      <PageHeader title="Notifications" />
      <GlassCard>
        <DataTable
          rows={data.notifications}
          cols={[
            col('title', 'Title'),
            col('detail', 'Detail'),
            col('severity', 'Severity'),
            col('at', 'At', date),
          ]}
          actions={(r) =>
            r.read ? (
              <StatusPill value="Read" />
            ) : (
              <button
                className="btn small"
                onClick={() => update('notifications', r.id, { read: true })}
              >
                Mark read
              </button>
            )
          }
        />
      </GlassCard>
    </div>
  );
}
