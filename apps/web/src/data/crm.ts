/**
 * CRM seed: leads, opportunities, activities.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { customers } from './customers';
import { employees } from './people';

export const leads: Row[] = Array.from({ length: 12 }, (_, i) => ({
  id: `lead-${i + 1}`,
  code: `LD-${300 + i}`,
  company: `Prospect Manufacturing ${i + 1} (fictional)`,
  contact: `Contact ${i + 1}`,
  source: ['Website', 'Trade show', 'Referral', 'Outbound'][i % 4],
  status: ['New', 'Qualified', 'Working', 'Converted'][i % 4],
  value: 18000 + i * 9500,
  owner: employees[(i * 2) % 24].name,
}));

export const opportunities: Row[] = Array.from({ length: 10 }, (_, i) => ({
  id: `opp-${i + 1}`,
  code: `OPP-${400 + i}`,
  company: customers[i % 14].name,
  stage: ['Discovery', 'Quote', 'Negotiation', 'Won', 'Lost'][i % 5],
  value: 35000 + i * 21000,
  probability: [20, 45, 70, 100, 0][i % 5],
  closeDate: demoDate(12, 20 + (i % 9)),
  owner: employees[(i * 3) % 24].name,
}));

export const activities: Row[] = opportunities.map((o, i) => ({
  id: `act-${i + 1}`,
  code: `ACT-${500 + i}`,
  company: o.company,
  type: ['Call', 'Email', 'Site visit', 'Quote follow-up'][i % 4],
  subject: `Follow up ${o.code}`,
  due: demoDate(12, 26 + (i % 5)),
  status: i % 3 === 0 ? 'Done' : 'Open',
  owner: o.owner,
}));
