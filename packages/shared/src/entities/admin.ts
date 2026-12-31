/**
 * System contracts: users, roles, audit, notifications, approvals.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface UserAccount extends Audited {
  code: string;
  name: string;
  email: string;
  role: string;
  plant: string;
  status: string;
  lastLogin: ISODate;
}

export interface Role extends Audited {
  code: string;
  name: string;
  permissions: number;
  users: number;
  status: string;
}

export interface AuditEntry extends Audited {
  code: string;
  actor: string;
  action: string;
  entity: string;
  detail: string;
  at: ISODate;
}

export interface Notification extends Audited {
  code: string;
  title: string;
  detail: string;
  severity: string;
  read: boolean;
  at: ISODate;
}

export interface Approval extends Audited {
  code: string;
  type: string;
  reference: string;
  amount: number;
  requester: string;
  status: string;
  due: ISODate;
}

export interface Webhook extends Audited {
  code: string;
  url: string;
  events: string;
  status: string;
  lastDelivery: ISODate;
}
