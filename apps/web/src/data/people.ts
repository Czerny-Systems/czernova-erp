/**
 * People seed: employees, attendance and the skills matrix.
 */
import type { Row } from '../lib/types';
import { demoDate } from './helpers';

const first = [
  'Alex',
  'Jordan',
  'Taylor',
  'Morgan',
  'Casey',
  'Riley',
  'Jamie',
  'Priya',
  'Marcus',
  'Elena',
  'David',
  'Sarah',
  'Omar',
  'Grace',
  'Henry',
  'Nina',
  'Paul',
  'Ruth',
  'Sam',
  'Tara',
  'Victor',
  'Wendy',
  'Yusuf',
  'Zoe',
];

const depts = [
  'Production',
  'Production',
  'Quality',
  'Maintenance',
  'Engineering',
  'Warehouse',
  'Purchasing',
  'Sales',
  'Finance',
  'HR',
];

export const employees: Row[] = first.map((f, i) => ({
  id: `emp-${i + 1}`,
  code: `EMP-${1000 + i}`,
  name: `${f} ${['Ames', 'Baker', 'Chen', 'Diaz', 'Evans', 'Frost', 'Garcia', 'Holt', 'Ivers', 'Jones', 'Kim', 'Lopez'][i % 12]}`,
  department: depts[i % depts.length],
  role: [
    'Operator',
    'Welder',
    'Inspector',
    'Technician',
    'Engineer',
    'Lead',
    'Buyer',
    'Rep',
    'Accountant',
    'Coordinator',
  ][i % 10],
  shift: i % 3 === 0 ? '2nd' : '1st',
  plant: i % 4 === 3 ? 'Nashua Plant' : 'Derry Plant',
  status: i === 21 ? 'On Leave' : 'Active',
  hireDate: demoDate(1 + (i % 11), 1 + (i % 27)),
  rate: 24 + (i % 9) * 2.5,
}));

export const attendance: Row[] = employees.slice(0, 20).map((e, i) => ({
  id: `att-${i + 1}`,
  employee: e.name,
  date: demoDate(12, 28),
  shift: e.shift,
  hours: 8 + (i % 3),
  overtime: i % 4 === 0 ? 2 : 0,
  status: i === 17 ? 'Absent' : i % 6 === 0 ? 'Late' : 'Present',
}));

export const skills: Row[] = employees.slice(0, 18).map((e, i) => ({
  id: `sk-${i + 1}`,
  employee: e.name,
  skill: [
    'MIG welding',
    'CNC setup',
    'Forklift',
    'Blueprint reading',
    'Quality inspection',
    'PLC troubleshooting',
  ][i % 6],
  level: 2 + (i % 4),
  certified: i % 4 !== 0,
  expiry: demoDate(6 + (i % 6), 1),
}));
