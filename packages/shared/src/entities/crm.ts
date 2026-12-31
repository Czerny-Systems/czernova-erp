/**
 * CRM contracts: leads, opportunities, activities.
 */
import type { Audited, ISODate } from "../primitives.js";

export interface Lead extends Audited {
  code: string;
  company: string;
  contact: string;
  source: string;
  status: string;
  value: number;
  owner: string;
}

export interface Opportunity extends Audited {
  code: string;
  company: string;
  stage: string;
  value: number;
  probability: number;
  closeDate: ISODate;
  owner: string;
}

export interface Activity extends Audited {
  code: string;
  company: string;
  type: string;
  subject: string;
  due: ISODate;
  status: string;
  owner: string;
}
