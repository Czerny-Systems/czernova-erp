/**
 * Engineering change requests, orders and documents (tabbed).
 */
import { useState } from 'react';
import { EntityView, Tabs } from '../../components/ui';
import { col, date, field } from '../shared';

export function Engineering() {
  const [tab, setTab] = useState('ECRs');
  return (
    <div className="view">
      <Tabs tabs={['ECRs', 'ECOs', 'Documents']} active={tab} onChange={setTab} />
      {tab === 'ECRs' && (
        <EntityView
          title="Engineering Change Requests"
          collection="ecrs"
          cols={[
            col('code', 'Code'),
            col('title', 'Title'),
            col('itemSku', 'Item'),
            col('status', 'Status'),
            col('requester', 'Requester'),
            col('priority', 'Priority'),
            col('date', 'Date', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('title', 'Title'),
            field('itemSku', 'Item SKU'),
            field('status', 'Status', 'select', ['Open', 'In Review', 'Approved', 'Rejected']),
            field('requester', 'Requester'),
            field('priority', 'Priority', 'select', ['Low', 'Normal', 'High', 'Critical']),
            field('date', 'Date', 'date'),
          ]}
        />
      )}
      {tab === 'ECOs' && (
        <EntityView
          title="Engineering Change Orders"
          collection="ecos"
          cols={[
            col('code', 'Code'),
            col('ecrCode', 'ECR'),
            col('title', 'Title'),
            col('status', 'Status'),
            col('effective', 'Effective', date),
            col('owner', 'Owner'),
          ]}
          fields={[
            field('code', 'Code'),
            field('ecrCode', 'ECR code'),
            field('title', 'Title'),
            field('status', 'Status', 'select', ['Draft', 'Approved', 'Implemented']),
            field('effective', 'Effective', 'date'),
            field('owner', 'Owner'),
          ]}
        />
      )}
      {tab === 'Documents' && (
        <EntityView
          title="Documents"
          collection="documents"
          cols={[
            col('code', 'Code'),
            col('title', 'Title'),
            col('type', 'Type'),
            col('revision', 'Rev'),
            col('status', 'Status'),
            col('owner', 'Owner'),
            col('updated', 'Updated', date),
          ]}
          fields={[
            field('code', 'Code'),
            field('title', 'Title'),
            field('type', 'Type'),
            field('revision', 'Revision'),
            field('status', 'Status', 'select', ['Draft', 'In Review', 'Released']),
            field('owner', 'Owner'),
            field('updated', 'Updated', 'date'),
          ]}
        />
      )}
    </div>
  );
}
