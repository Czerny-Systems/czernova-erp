/**
 * Leads, opportunities and activities (tabbed).
 */
import { useState } from 'react';
import { useStore } from '../../store';
import { EntityView, GlassCard, Tabs } from '../../components/ui';
import { BarChart } from '../../components/charts';
import { weightedPipeline } from '../../lib/crm';
import { fmtCurrency } from '../../lib/format';
import { groupSum } from '../../lib/table';
import { col, date, field, money, pctF } from '../shared';

export function Crm() {
  const [tab, setTab] = useState('Opportunities');
  const { data } = useStore();
  return (
    <div className="view">
      <Tabs tabs={['Leads', 'Opportunities', 'Activities']} active={tab} onChange={setTab} />
      {tab === 'Leads' && (
        <EntityView
          title="Leads"
          collection="leads"
          cols={[
            col('code', 'Code'),
            col('company', 'Company'),
            col('contact', 'Contact'),
            col('source', 'Source'),
            col('status', 'Status'),
            col('value', 'Value', money),
            col('owner', 'Owner'),
          ]}
          fields={[
            field('code', 'Code'),
            field('company', 'Company'),
            field('contact', 'Contact'),
            field('source', 'Source'),
            field('status', 'Status', 'select', [
              'New',
              'Qualified',
              'Working',
              'Converted',
              'Lost',
            ]),
            field('value', 'Value', 'number'),
            field('owner', 'Owner'),
          ]}
        />
      )}
      {tab === 'Opportunities' && (
        <EntityView
          title="Opportunities"
          collection="opportunities"
          kpis={[
            {
              label: 'Weighted pipeline',
              value: fmtCurrency(weightedPipeline(data.opportunities)),
            },
            {
              label: 'Open opps',
              value: String(
                data.opportunities.filter((o) => !['Won', 'Lost'].includes(o.stage)).length,
              ),
            },
          ]}
          cols={[
            col('code', 'Code'),
            col('company', 'Company'),
            col('stage', 'Stage'),
            col('value', 'Value', money),
            col('probability', 'Probability %', pctF),
            col('closeDate', 'Close', date),
            col('owner', 'Owner'),
          ]}
          fields={[
            field('code', 'Code'),
            field('company', 'Company'),
            field('stage', 'Stage', 'select', ['Discovery', 'Quote', 'Negotiation', 'Won', 'Lost']),
            field('value', 'Value', 'number'),
            field('probability', 'Probability %', 'number'),
            field('closeDate', 'Close date', 'date'),
            field('owner', 'Owner'),
          ]}
        >
          <GlassCard title="Pipeline by stage">
            <BarChart data={groupSum(data.opportunities, 'stage', 'value')} />
          </GlassCard>
        </EntityView>
      )}
      {tab === 'Activities' && (
        <EntityView
          title="Activities"
          collection="activities"
          cols={[
            col('code', 'Code'),
            col('company', 'Company'),
            col('type', 'Type'),
            col('subject', 'Subject'),
            col('due', 'Due', date),
            col('status', 'Status'),
            col('owner', 'Owner'),
          ]}
          fields={[
            field('code', 'Code'),
            field('company', 'Company'),
            field('type', 'Type', 'select', ['Call', 'Email', 'Site visit', 'Quote follow-up']),
            field('subject', 'Subject'),
            field('due', 'Due', 'date'),
            field('status', 'Status', 'select', ['Open', 'Done']),
            field('owner', 'Owner'),
          ]}
        />
      )}
    </div>
  );
}
