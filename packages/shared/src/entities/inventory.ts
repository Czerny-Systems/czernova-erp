/**
 * Inventory entity contracts: items, stock, locations, lots, counts.
 */
import type { ItemType, Uom } from "../enums.js";
import type { Audited, ID, ISODate } from "../primitives.js";

export interface Item extends Audited {
  sku: string;
  name: string;
  type: ItemType;
  uom: Uom;
  onHand: number;
  allocated: number;
  safetyStock: number;
  reorderPoint: number;
  unitCost: number;
  price: number;
  leadTimeDays: number;
  location: string;
  plant: string;
  status: string;
  abcClass?: string;
  annualUsage?: number;
}

export interface StockLevel {
  itemId: ID;
  location: string;
  onHand: number;
  allocated: number;
  available: number;
}

export interface Location extends Audited {
  code: string;
  name: string;
  plant: string;
  type: string;
  capacity: number;
  utilization: number;
  status: string;
}

export interface Lot extends Audited {
  itemSku: string;
  lot: string;
  qty: number;
  location: string;
  expiry: ISODate;
  status: string;
}

export interface CycleCount extends Audited {
  code: string;
  location: string;
  itemSku: string;
  expected: number;
  counted: number;
  variance: number;
  status: string;
  assignee: string;
  due: ISODate;
}
