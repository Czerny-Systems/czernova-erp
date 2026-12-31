/**
 * Supplier seed for Apex Fabrication Works (fictional).
 */
import type { Row } from '../lib/types';

const supNames = [
  'Granite State Metals',
  'Merrimack Fastener Co',
  'New England Bearing',
  'Precision Motion Supply',
  'Atlantic Hydraulics',
  'Bay State Electronics',
  'Granite Coatings',
  'Northern Tooling Group',
  'Riverbend Plastics',
  'Summit Motor Works',
  'Lakeside Industrial',
  'Pioneer Chain & Sprocket',
];

export const suppliers: Row[] = supNames.map((name, i) => ({
  id: `sup-${i + 1}`,
  code: `SUP-${100 + i}`,
  name,
  category: [
    'Metals',
    'Fasteners',
    'Bearings',
    'Motion',
    'Hydraulics',
    'Electronics',
    'Coatings',
    'Tooling',
    'Plastics',
    'Motors',
    'General',
    'Chain',
  ][i],
  contact: `Buyer contact ${i + 1}`,
  email: `sales${i + 1}@example.invalid`,
  leadTimeDays: 5 + i * 2,
  onTimePct: 82 + ((i * 7) % 17),
  qualityPct: 90 + ((i * 3) % 10),
  status: i === 10 ? 'Watch' : 'Active',
  spend: 42000 + i * 18500,
}));
