/**
 * Engineering contracts: ECRs, ECOs, controlled documents.
 */
import type { Priority } from "../enums.js";
import type { Audited, ISODate } from "../primitives.js";

export interface Ecr extends Audited {
  code: string;
  title: string;
  itemSku: string;
  status: string;
  requester: string;
  priority: Priority;
  date: ISODate;
}

export interface Eco extends Audited {
  code: string;
  ecrCode: string;
  title: string;
  status: string;
  effective: ISODate;
  owner: string;
}

export interface DocumentRecord extends Audited {
  code: string;
  title: string;
  type: string;
  revision: string;
  status: string;
  owner: string;
  updated: ISODate;
}
