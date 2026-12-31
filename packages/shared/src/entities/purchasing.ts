/**
 * Purchasing contracts: suppliers, RFQs, purchase orders.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface Supplier extends Audited {
  code: string;
  name: string;
  category: string;
  contact: string;
  email: string;
  leadTimeDays: number;
  onTimePct: number;
  qualityPct: number;
  status: string;
  spend: number;
}

export interface Rfq extends Audited {
  code: string;
  supplier: string;
  itemSku: string;
  qty: number;
  quotedPrice: number;
  status: string;
  due: ISODate;
}

export interface PurchaseOrder extends Audited {
  code: string;
  supplier: string;
  itemSku: string;
  qty: number;
  received: number;
  unitCost: number;
  total: number;
  status: string;
  due: ISODate;
}
