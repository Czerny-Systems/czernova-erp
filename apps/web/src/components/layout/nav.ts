/**
 * Sidebar navigation model: modules grouped the way a manufacturing operation thinks about them. Route ids are hash routes and must stay stable (screenshot tooling and bookmarks depend on them).
 */

export interface NavItem {
  route: string;
  label: string;
}

export interface NavGroup {
  group: string;
  items: NavItem[];
}

const item = (route: string, label: string): NavItem => ({ route, label });

export const NAV: NavGroup[] = [
  {
    group: 'Overview',
    items: [
      item('dashboard', 'Dashboard'),
      item('approvals', 'Approvals'),
      item('notifications', 'Notifications'),
      item('reports', 'Reports'),
    ],
  },
  {
    group: 'Inventory & Engineering',
    items: [
      item('inventory', 'Inventory'),
      item('locations', 'Locations'),
      item('lots', 'Lots'),
      item('cycle-counts', 'Cycle Counts'),
      item('bom', 'BOMs'),
      item('engineering', 'Engineering'),
    ],
  },
  {
    group: 'Planning & Production',
    items: [
      item('mrp', 'MRP'),
      item('work-orders', 'Work Orders'),
      item('schedule', 'Schedule'),
      item('capacity', 'Capacity'),
      item('shopfloor', 'Shop Floor'),
      item('oee', 'OEE'),
    ],
  },
  {
    group: 'Quality',
    items: [item('quality', 'Inspections'), item('ncr-capa', 'NCR / CAPA'), item('spc', 'SPC')],
  },
  {
    group: 'Supply Chain',
    items: [
      item('suppliers', 'Suppliers'),
      item('purchasing', 'Purchasing'),
      item('receiving', 'Receiving'),
      item('warehouse', 'Warehouse'),
    ],
  },
  {
    group: 'Sales & CRM',
    items: [
      item('customers', 'Customers'),
      item('quotes', 'Quotes'),
      item('sales-orders', 'Sales Orders'),
      item('shipments', 'Shipments'),
      item('crm', 'CRM'),
    ],
  },
  {
    group: 'Finance',
    items: [
      item('finance', 'Accounts'),
      item('journal', 'Journal'),
      item('ap-ar', 'AP / AR'),
      item('invoices', 'Invoices'),
    ],
  },
  {
    group: 'People & Assets',
    items: [
      item('employees', 'Employees'),
      item('attendance', 'Attendance'),
      item('skills', 'Skills'),
      item('maintenance', 'Maintenance'),
    ],
  },
  {
    group: 'System',
    items: [
      item('admin', 'Admin'),
      item('audit', 'Audit Log'),
      item('settings', 'Settings'),
      item('onboarding', 'Onboarding'),
      item('help', 'Help'),
      item('legal', 'Legal'),
    ],
  },
];

/** Flat list of every nav destination, used by the command palette. */
export const ALL_NAV_ITEMS = NAV.flatMap((g) =>
  g.items.map((i) => ({ route: i.route, label: i.label, group: g.group })),
);
