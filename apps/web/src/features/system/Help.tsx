/**
 * Help, keyboard shortcuts and the end-to-end workflow.
 */
import { DataTable, GlassCard, PageHeader } from '../../components/ui';
import { col } from '../shared';

export function Help() {
  return (
    <div className="view">
      <PageHeader title="Help & Shortcuts" />
      <GlassCard>
        <DataTable
          rows={[
            ['Ctrl+K', 'Command palette'],
            ['g then d', 'Dashboard'],
            ['g then i', 'Inventory'],
            ['g then m', 'MRP'],
            ['?', 'This help page'],
            ['Esc', 'Close dialog / palette'],
          ].map((x, i) => ({ id: String(i), keys: x[0], action: x[1] }))}
          cols={[col('keys', 'Keys'), col('action', 'Action')]}
        />
        <p className="muted">
          Workflow: plan in MRP → release work orders → post on Shop Floor → inspect in Quality →
          ship from Warehouse → invoice in Finance. Demo data is fictional; changes live only in
          this browser session unless the API is connected.
        </p>
      </GlassCard>
    </div>
  );
}
