/**
 * Finance contracts: GL accounts, journal, AP/AR, invoices.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface GlAccount extends Audited {
  code: string;
  name: string;
  type: string;
  balance: number;
  status: string;
}

export interface JournalEntry extends Audited {
  code: string;
  date: ISODate;
  account: string;
  description: string;
  debit: number;
  credit: number;
  status: string;
}

export interface ApArRecord extends Audited {
  code: string;
  party: string;
  amount: number;
  paid: number;
  due: ISODate;
  status: string;
  aging: string;
}

export interface Invoice extends Audited {
  code: string;
  customer: string;
  amount: number;
  paid: number;
  status: string;
  due: ISODate;
  issued: ISODate;
}
