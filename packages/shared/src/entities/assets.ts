/**
 * Asset and maintenance contracts.
 */
import type { Priority } from "../enums.js";
import type { Audited, ISODate } from "../primitives.js";

export interface Asset extends Audited {
  code: string;
  name: string;
  type: string;
  plant: string;
  status: string;
  criticality: string;
  lastService: ISODate;
  nextService: ISODate;
  value: number;
}

export interface MaintenanceSchedule extends Audited {
  code: string;
  asset: string;
  task: string;
  frequency: string;
  nextDue: ISODate;
  status: string;
  assignee: string;
}

export interface MaintenanceRequest extends Audited {
  code: string;
  asset: string;
  issue: string;
  priority: Priority;
  status: string;
  requested: ISODate;
  assignee: string;
}
