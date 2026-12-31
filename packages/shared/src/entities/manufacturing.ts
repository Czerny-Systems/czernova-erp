/**
 * Manufacturing contracts: BOMs, MRP, work centers/orders, routings, OEE.
 */
import type { Priority, Uom } from "../enums.js";
import type { Audited, ISODate } from "../primitives.js";

export interface BomLine {
  itemSku: string;
  description: string;
  qty: number;
  uom: Uom;
  unitCost: number;
  scrapPct: number;
}

export interface Bom extends Audited {
  code: string;
  parentSku: string;
  description: string;
  revision: string;
  status: string;
  lines: BomLine[];
  laborCost: number;
  overheadCost: number;
}

export interface MrpDemand {
  itemSku: string;
  gross: number;
  onHand: number;
  allocated: number;
  scheduledReceipts: number;
  net: number;
  due: ISODate;
}

export interface PlannedOrder extends Audited {
  code: string;
  itemSku: string;
  qty: number;
  due: ISODate;
  source: string;
  status: string;
}

export interface WorkCenter extends Audited {
  code: string;
  name: string;
  plant: string;
  capacityHrs: number;
  loadedHrs: number;
  efficiency: number;
  status: string;
}

export interface WorkOrder extends Audited {
  code: string;
  itemSku: string;
  description: string;
  qty: number;
  completed: number;
  scrap: number;
  workCenter: string;
  status: string;
  priority: Priority;
  start: ISODate;
  due: ISODate;
  cost: number;
}

export interface Routing extends Audited {
  code: string;
  itemSku: string;
  operation: string;
  workCenter: string;
  setupHrs: number;
  runHrs: number;
  sequence: number;
}

export interface DowntimeEvent extends Audited {
  workCenter: string;
  reason: string;
  minutes: number;
  date: ISODate;
  status: string;
}

export interface OeeRecord {
  workCenter: string;
  availability: number;
  performance: number;
  quality: number;
  oee: number;
}
