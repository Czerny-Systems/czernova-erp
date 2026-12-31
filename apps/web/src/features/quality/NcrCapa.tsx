/**
 * Nonconformance reports and corrective actions (tabbed).
 */
import { useState } from 'react';
import { EntityView, Tabs } from '../../components/ui';
import { col, date, field } from '../shared';

export function NcrCapa() {
  const [tab, setTab] = useState('NCRs');
  return (
    <div className="view">
      <Tabs tabs={['NCRs', 'CAPAs']} active={tab} onChange={setTab} />
      {tab === 'NCRs' ? (
        <EntityView
          title="Nonconformances (NCR)"
          collection="ncrs"
          cols={[
            col('code', 'Code'),
            col('itemSku', 'Item'),
            col('severity', 'Severity'),
            col('description', 'Description'),
            col('status', 'Status'),
            col('owner', 'Owner'),
            col('due', 'Due', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('itemSku', 'Item SKU'),
            field('severity', 'Severity', 'select', ['Minor', 'Major', 'Critical']),
            field('description', 'Description'),
            field('status', 'Status', 'select', ['Open', 'InProgress', 'Closed']),
            field('owner', 'Owner'),
            field('due', 'Due', 'date'),
          ]}
        />
      ) : (
        <EntityView
          title="Corrective Actions (CAPA)"
          collection="capas"
          cols={[
            col('code', 'Code'),
            col('ncrCode', 'NCR'),
            col('action', 'Action'),
            col('status', 'Status'),
            col('owner', 'Owner'),
            col('due', 'Due', date),
            col('effectiveness', 'Effectiveness'),
          ]}
          fields={[
            field('code', 'Code'),
            field('ncrCode', 'NCR code'),
            field('action', 'Action'),
            field('status', 'Status', 'select', ['Open', 'InProgress', 'Closed']),
            field('owner', 'Owner'),
            field('due', 'Due', 'date'),
            field('effectiveness', 'Effectiveness', 'select', ['Pending', 'Verified']),
          ]}
        />
      )}
    </div>
  );
}
