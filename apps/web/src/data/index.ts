/**
 * Demo seed assembly: every collection for the fictional Apex Fabrication Works, keyed by collection name for the store. Demo data only.
 */
import type { Row } from '../lib/types';
import { items } from './items';
import { suppliers } from './suppliers';
import { customers } from './customers';
import { attendance, employees, skills } from './people';
import { cycleCounts, locations, lots } from './inventory';
import { boms, downtime, oee, routings, workCenters, workOrders } from './production';
import { purchaseOrders, rfqs } from './purchasing';
import { pickLists, quotes, salesOrders, shipments } from './sales';
import { capas, inspections, ncrs } from './quality';
import { accounts, ap, ar, invoices, journal } from './finance';
import { assets, maintenanceRequests, maintenanceSchedules } from './maintenance';
import { documents, ecos, ecrs } from './engineering';
import { activities, leads, opportunities } from './crm';
import { approvals, auditLog, notifications, roles, users, webhooks } from './admin';

export { spcValues } from './quality';

/** All demo collections, keyed by the names the store and views use. */
export const demoData: Record<string, Row[]> = {
  items,
  locations,
  lots,
  cycleCounts,
  boms,
  workOrders,
  workCenters,
  routings,
  downtime,
  oee,
  inspections,
  ncrs,
  capas,
  suppliers,
  rfqs,
  purchaseOrders,
  customers,
  quotes,
  salesOrders,
  shipments,
  pickLists,
  accounts,
  journal,
  ap,
  ar,
  invoices,
  employees,
  attendance,
  skills,
  assets,
  maintenanceSchedules,
  maintenanceRequests,
  ecrs,
  ecos,
  documents,
  leads,
  opportunities,
  activities,
  users,
  roles,
  auditLog,
  notifications,
  approvals,
  webhooks,
};

/** Deep copy of the seed so each session starts from a pristine dataset. */
export const cloneDemo = (): Record<string, Row[]> =>
  JSON.parse(JSON.stringify(demoData)) as Record<string, Row[]>;
