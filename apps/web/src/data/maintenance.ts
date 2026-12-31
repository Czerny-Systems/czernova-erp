/**
 * Maintenance seed: assets, preventive schedules and work requests.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';
import { employees } from './people';

export const assets: Row[] = Array.from({ length: 14 }, (_, i) => ({
  id: `as-${i + 1}`,
  code: `AST-${500 + i}`,
  name:
    [
      'Laser cutter',
      'Press brake',
      'CNC mill',
      'CNC lathe',
      'Weld robot',
      'Powder booth',
      'Forklift',
      'Air compressor',
      'Crane 5T',
      'Test bench',
    ][i % 10] + ` ${Math.floor(i / 10) + 1}`,
  type: [
    'Production',
    'Production',
    'Production',
    'Production',
    'Production',
    'Finishing',
    'Material handling',
    'Utility',
    'Material handling',
    'Quality',
  ][i % 10],
  plant: i % 4 === 3 ? 'Nashua Plant' : 'Derry Plant',
  status: i === 4 ? 'Down' : i % 5 === 0 ? 'Maintenance' : 'Running',
  criticality: ['High', 'Medium', 'High', 'Critical'][i % 4],
  lastService: demoDate(11, 5 + i),
  nextService: demoDate(12, 20 + (i % 9)),
  value: 45000 + i * 38000,
}));

export const maintenanceSchedules: Row[] = assets.slice(0, 12).map((a, i) => ({
  id: `ms-${i + 1}`,
  code: `PM-${700 + i}`,
  asset: a.name,
  task: ['Lubrication & inspection', 'Filter replacement', 'Calibration', 'Belt / chain check'][
    i % 4
  ],
  frequency: ['Weekly', 'Monthly', 'Quarterly', 'Monthly'][i % 4],
  nextDue: demoDate(12, 22 + (i % 7)),
  status: i % 4 === 0 ? 'Overdue' : 'Scheduled',
  assignee: employees[(i * 4) % 24].name,
}));

export const maintenanceRequests: Row[] = assets.slice(0, 9).map((a, i) => ({
  id: `mr-${i + 1}`,
  code: `MR-${800 + i}`,
  asset: a.name,
  issue: ['Unusual vibration', 'Hydraulic leak', 'Sensor fault', 'Worn tooling'][i % 4],
  priority: ['High', 'Normal', 'Critical', 'Normal'][i % 4],
  status: ['Open', 'InProgress', 'Completed'][i % 3],
  requested: demoDate(12, 18 + i),
  assignee: employees[(i * 3) % 24].name,
}));
