/**
 * Pending approvals with approve/reject actions.
 */
import { useStore } from '../../store';
import { DataTable, GlassCard, PageHeader, StatusPill } from '../../components/ui';
import { col, date, money } from '../shared';

export function Approvals() {
  const { data, update } = useStore();
  return (
    <div className="view">
      <PageHeader title="Approvals" subtitle="Decide pending demo approvals." />
      <GlassCard>
        <DataTable
          rows={data.approvals}
          cols={[
            col('code', 'Code'),
            col('type', 'Type'),
            col('reference', 'Reference'),
            col('amount', 'Amount', money),
            col('requester', 'Requester'),
            col('status', 'Status'),
            col('due', 'Due', date),
          ]}
          actions={(r) =>
            r.status === 'Pending' ? (
              <span className="row-actions">
                <button
                  className="btn small primary"
                  onClick={() => update('approvals', r.id, { status: 'Approved' })}
                >
                  Approve
                </button>
                <button
                  className="btn small danger"
                  onClick={() => update('approvals', r.id, { status: 'Rejected' })}
                >
                  Reject
                </button>
              </span>
            ) : (
              <StatusPill value={r.status} />
            )
          }
        />
      </GlassCard>
    </div>
  );
}
