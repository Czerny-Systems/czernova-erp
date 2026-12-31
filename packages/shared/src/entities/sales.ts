/**
 * Sales contracts: customers, quotes, orders, shipments, pick lists.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface Customer extends Audited {
  code: string;
  name: string;
  segment: string;
  contact: string;
  email: string;
  creditLimit: number;
  balance: number;
  status: string;
}

export interface Quote extends Audited {
  code: string;
  customer: string;
  itemSku: string;
  qty: number;
  price: number;
  total: number;
  status: string;
  validUntil: ISODate;
}

export interface SalesOrder extends Audited {
  code: string;
  customer: string;
  itemSku: string;
  qty: number;
  shipped: number;
  price: number;
  total: number;
  status: string;
  due: ISODate;
}

export interface Shipment extends Audited {
  code: string;
  salesOrder: string;
  customer: string;
  carrier: string;
  tracking: string;
  status: string;
  shipDate: ISODate;
  weightLb: number;
}

export interface PickList extends Audited {
  code: string;
  salesOrder: string;
  itemSku: string;
  qty: number;
  picked: number;
  location: string;
  status: string;
  assignee: string;
}
