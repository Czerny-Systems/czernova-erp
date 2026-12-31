/**
 * Hash-route table: maps each route id to its feature view. Route ids are a stable public surface (bookmarks, screenshots) — do not rename them.
 */

import type React from 'react';
import { Admin, Audit } from './features/admin';
import { BomDetail, Boms } from './features/bom';
import { Crm } from './features/crm';
import { Dashboard } from './features/dashboard';
import { Engineering } from './features/engineering';
import { ApAr, Finance, Invoices, Journal } from './features/finance';
import { Attendance, Employees, Skills } from './features/hr';
import { CycleCounts, Inventory, ItemDetail, Locations, Lots } from './features/inventory';
import { Maintenance } from './features/maintenance';
import { Mrp } from './features/mrp';
import { Capacity, Schedule, WorkOrders } from './features/production';
import { Suppliers, Purchasing, Receiving } from './features/purchasing';
import { NcrCapa, Quality, Spc } from './features/quality';
import { Reports } from './features/reports';
import { Customers, Quotes, SalesOrders, Shipments } from './features/sales';
import { Oee, Shopfloor } from './features/shopfloor';
import {
  Approvals,
  Help,
  Legal,
  NotFound,
  Notifications,
  Onboarding,
  SearchResults,
  Settings,
} from './features/system';
import { Warehouse } from './features/warehouse';

/** Render the view for a parsed hash route. Unknown routes render the 404 view. */
export function renderRoute(path: string, params: URLSearchParams): React.ReactNode {
  switch (path) {
    case 'dashboard':
      return <Dashboard />;
    case 'inventory':
      return <Inventory />;
    case 'item-detail':
      return <ItemDetail id={params.get('id') || undefined} />;
    case 'locations':
      return <Locations />;
    case 'lots':
      return <Lots />;
    case 'cycle-counts':
      return <CycleCounts />;
    case 'bom':
      return <Boms />;
    case 'bom-detail':
      return <BomDetail id={params.get('id') || undefined} />;
    case 'mrp':
      return <Mrp />;
    case 'work-orders':
      return <WorkOrders />;
    case 'schedule':
      return <Schedule />;
    case 'capacity':
      return <Capacity />;
    case 'shopfloor':
      return <Shopfloor />;
    case 'oee':
      return <Oee />;
    case 'quality':
      return <Quality />;
    case 'ncr-capa':
      return <NcrCapa />;
    case 'spc':
      return <Spc />;
    case 'suppliers':
      return <Suppliers />;
    case 'purchasing':
      return <Purchasing />;
    case 'receiving':
      return <Receiving />;
    case 'customers':
      return <Customers />;
    case 'quotes':
      return <Quotes />;
    case 'sales-orders':
      return <SalesOrders />;
    case 'shipments':
      return <Shipments />;
    case 'warehouse':
      return <Warehouse />;
    case 'finance':
      return <Finance />;
    case 'journal':
      return <Journal />;
    case 'ap-ar':
      return <ApAr />;
    case 'invoices':
      return <Invoices />;
    case 'employees':
      return <Employees />;
    case 'attendance':
      return <Attendance />;
    case 'skills':
      return <Skills />;
    case 'maintenance':
      return <Maintenance />;
    case 'engineering':
      return <Engineering />;
    case 'crm':
      return <Crm />;
    case 'reports':
      return <Reports />;
    case 'admin':
      return <Admin />;
    case 'audit':
      return <Audit />;
    case 'settings':
      return <Settings />;
    case 'search':
      return <SearchResults q={params.get('q') || ''} />;
    case 'notifications':
      return <Notifications />;
    case 'approvals':
      return <Approvals />;
    case 'help':
      return <Help />;
    case 'legal':
      return <Legal />;
    case 'onboarding':
      return <Onboarding />;
    default:
      return <NotFound />;
  }
}
